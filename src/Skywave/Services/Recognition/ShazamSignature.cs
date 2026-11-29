// Song recognition fingerprint, ported to C# from shazamio-core 2.1.0
// (https://github.com/shazamio/shazamio-core), MIT License, Copyright (c) 2024 dotX12.
// See THIRD-PARTY-NOTICES.md in the repository root.

namespace Skywave.Services.Recognition;

/// <summary>
/// Builds the audio "signature" Shazam's recognition service expects from 16 kHz mono samples:
/// a spectrogram is scanned for prominent peaks in four frequency bands, and the peaks are packed
/// into Shazam's binary signature format.
/// </summary>
public static class ShazamSignature
{
    public const int SampleRate = 16000;

    private const int FrameLength = 2048;
    private const int HopLength = 128;
    private const int BinCount = FrameLength / 2 + 1;
    private const int HistoryLength = 256;
    private const int PeakLag = 45;
    private const int ReferenceLag = 48;
    private const int FirstPeakBin = 10;
    private const int LastPeakBin = 1014;
    private const float MinPeakPower = 1f / 64f;

    private static readonly int[] FrequencyNeighbourDistances = [2, 3, 6, 9];
    private static readonly int[] TimeNeighbourDistances = [4, 7, 14, 21, 28, 35, 42];
    private static readonly int[] SpreadBackLags = [1, 3, 6];
    private static readonly float[] HannWindow = CreateHannWindow();

    private const string DataUriPrefix = "data:audio/vnd.shazam.sig;base64,";
    private const uint HeaderMagic = 0xcafe2580;
    private const uint HeaderSecondMagic = 0x94119c00;
    private const uint HeaderFixedValue = 0x007c0000;
    private const uint BodyMagic = 0x40000000;
    private const uint BandMarkerBase = 0x60030040;
    private const uint SampleRateId16k = 3;
    private const byte FrameEscape = 0xff;

    private readonly record struct Peak(uint Frame, ushort Magnitude, ushort RefinedBin);

    /// <summary>The signature as a data URI, plus the length of audio it describes in milliseconds.</summary>
    public static (string Uri, int DurationMs) Create(ReadOnlySpan<short> samples)
    {
        var peaks = FindPeaks(samples);
        var bytes = Encode(peaks, (uint)samples.Length);
        var durationMs = (int)(samples.Length / (float)SampleRate * 1000f);
        return (DataUriPrefix + Convert.ToBase64String(bytes), durationMs);
    }

    // ── Spectrogram and peak picking ───────────────────────────────────────

    private sealed class Frame
    {
        public readonly float[] Power = new float[BinCount];
        public readonly float[] Spread = new float[BinCount];
    }

    private static List<Peak>[] FindPeaks(ReadOnlySpan<short> samples)
    {
        var bands = new List<Peak>[4];
        var history = new Frame[HistoryLength];
        for (var i = 0; i < HistoryLength; i++)
            history[i] = new Frame();

        var window = new short[FrameLength];
        var real = new double[FrameLength];
        var imaginary = new double[FrameLength];
        var count = 0;

        int Slot(int lag) => (count + HistoryLength - 1 - lag) % HistoryLength;

        for (var start = 0; start + HopLength <= samples.Length; start += HopLength)
        {
            // Slide the frame one hop and add the new samples at the end.
            Array.Copy(window, HopLength, window, 0, FrameLength - HopLength);
            samples.Slice(start, HopLength).CopyTo(window.AsSpan(FrameLength - HopLength));

            for (var i = 0; i < FrameLength; i++)
            {
                real[i] = window[i] * HannWindow[i];
                imaginary[i] = 0;
            }

            Fft(real, imaginary);

            var power = new float[BinCount];
            for (var bin = 0; bin < BinCount; bin++)
            {
                var value = (float)((real[bin] * real[bin] + imaginary[bin] * imaginary[bin]) / 131072.0);
                power[bin] = MathF.Max(value, 1e-10f);
            }

            var spread = (float[])power.Clone();
            for (var bin = 0; bin + 2 < BinCount; bin++)
                spread[bin] = MathF.Max(MathF.Max(power[bin], power[bin + 1]), power[bin + 2]);

            count++;

            foreach (var lag in SpreadBackLags)
            {
                var earlier = history[Slot(lag)].Spread;
                for (var bin = 0; bin < BinCount; bin++)
                    earlier[bin] = MathF.Max(earlier[bin], spread[bin]);
            }

            var current = history[Slot(0)];
            power.CopyTo(current.Power, 0);
            spread.CopyTo(current.Spread, 0);

            if (count > PeakLag)
                PickPeaks(history, Slot, (uint)(count - 1 - PeakLag), bands);
        }

        return bands;
    }

    private static void PickPeaks(Frame[] history, Func<int, int> slot, uint frameIndex, List<Peak>[] bands)
    {
        var candidate = history[slot(PeakLag)].Power;
        var reference = history[slot(ReferenceLag)].Spread;

        var timeNeighbours = new float[TimeNeighbourDistances.Length * 2][];
        for (var i = 0; i < TimeNeighbourDistances.Length; i++)
        {
            timeNeighbours[i * 2] = history[slot(ReferenceLag - TimeNeighbourDistances[i])].Spread;
            timeNeighbours[i * 2 + 1] = history[slot(ReferenceLag + TimeNeighbourDistances[i])].Spread;
        }

        for (var bin = FirstPeakBin; bin <= LastPeakBin; bin++)
        {
            var power = candidate[bin];
            var below = bin - 1;

            if (power < MinPeakPower || power < reference[below])
                continue;

            var isPeak = true;
            foreach (var distance in FrequencyNeighbourDistances)
            {
                if (!(power > reference[below - distance] && power > reference[below + distance]))
                {
                    isPeak = false;
                    break;
                }
            }

            if (isPeak)
            {
                foreach (var frame in timeNeighbours)
                {
                    if (!(power > frame[below]))
                    {
                        isPeak = false;
                        break;
                    }
                }
            }

            if (!isPeak)
                continue;

            var magnitude = LogMagnitude(power);
            var refinedBin = RefineBin(bin, LogMagnitude(candidate[bin - 1]), magnitude, LogMagnitude(candidate[bin + 1]));
            var frequencyHz = refinedBin * 125u / 1024u;

            var band = frequencyHz switch
            {
                >= 250 and <= 519 => 0,
                >= 520 and <= 1449 => 1,
                >= 1450 and <= 3499 => 2,
                >= 3500 and <= 5500 => 3,
                _ => -1,
            };
            if (band < 0)
                continue;

            (bands[band] ??= []).Add(new Peak(frameIndex, SaturateToUShort(magnitude), refinedBin));
        }
    }

    private static float LogMagnitude(float power) => MathF.Max(MathF.Log(power), 1f / 64f) * 1477.3f + 6144f;

    private static ushort RefineBin(int bin, float below, float peak, float above)
    {
        var curvature = peak * 2f - below - above;
        var vertexOffset = (above - below) * 32f / curvature;
        var offset = float.IsFinite(vertexOffset) ? (int)Math.Clamp(vertexOffset, int.MinValue, int.MaxValue) : 0;
        return unchecked((ushort)(bin * 64 + offset));
    }

    private static ushort SaturateToUShort(float value) =>
        float.IsNaN(value) ? (ushort)0 : (ushort)Math.Clamp(value, 0f, ushort.MaxValue);

    // numpy.hanning(FRAME_LENGTH + 2)[1:-1]
    private static float[] CreateHannWindow()
    {
        var window = new float[FrameLength];
        for (var i = 0; i < FrameLength; i++)
        {
            var value = Math.Sin(Math.PI * (i + 1) / (FrameLength + 1));
            window[i] = (float)(value * value);
        }
        return window;
    }

    /// <summary>In-place iterative radix-2 FFT, unnormalized, forward direction.</summary>
    private static void Fft(double[] real, double[] imaginary)
    {
        var n = real.Length;

        for (int i = 1, j = 0; i < n; i++)
        {
            var bit = n >> 1;
            for (; (j & bit) != 0; bit >>= 1)
                j ^= bit;
            j ^= bit;

            if (i < j)
            {
                (real[i], real[j]) = (real[j], real[i]);
                (imaginary[i], imaginary[j]) = (imaginary[j], imaginary[i]);
            }
        }

        for (var length = 2; length <= n; length <<= 1)
        {
            var angle = -2 * Math.PI / length;
            var stepReal = Math.Cos(angle);
            var stepImaginary = Math.Sin(angle);

            for (var start = 0; start < n; start += length)
            {
                double wReal = 1, wImaginary = 0;
                for (var k = 0; k < length / 2; k++)
                {
                    var a = start + k;
                    var b = a + length / 2;
                    var tReal = real[b] * wReal - imaginary[b] * wImaginary;
                    var tImaginary = real[b] * wImaginary + imaginary[b] * wReal;

                    real[b] = real[a] - tReal;
                    imaginary[b] = imaginary[a] - tImaginary;
                    real[a] += tReal;
                    imaginary[a] += tImaginary;

                    var nextReal = wReal * stepReal - wImaginary * stepImaginary;
                    wImaginary = wReal * stepImaginary + wImaginary * stepReal;
                    wReal = nextReal;
                }
            }
        }
    }

    // ── Signature format ───────────────────────────────────────────────────

    private static byte[] Encode(List<Peak>[] bands, uint sampleCount)
    {
        var body = new List<byte>();

        for (var band = 0; band < bands.Length; band++)
        {
            if (bands[band] is not { } peaks)
                continue;

            var encoded = EncodePeaks(peaks);
            AddUInt32(body, BandMarkerBase + (uint)band);
            AddUInt32(body, (uint)encoded.Count);
            body.AddRange(encoded);
            while (body.Count % 4 != 0)
                body.Add(0);
        }

        // The body opens with its own magic and length, and both lengths count them.
        var bodyLength = (uint)(body.Count + 8);
        var paddedSampleCount = sampleCount + SampleRate * 24 / 100;

        uint[] words =
        [
            HeaderMagic, 0, bodyLength, HeaderSecondMagic, 0, 0, 0,
            SampleRateId16k << 27, 0, 0, paddedSampleCount, HeaderFixedValue,
            BodyMagic, bodyLength,
        ];

        var signature = new List<byte>(words.Length * 4 + body.Count);
        foreach (var word in words)
            AddUInt32(signature, word);
        signature.AddRange(body);

        var bytes = signature.ToArray();
        var checksum = Crc32(bytes.AsSpan(8));
        BitConverter.TryWriteBytes(bytes.AsSpan(4, 4), checksum);
        if (!BitConverter.IsLittleEndian)
            bytes.AsSpan(4, 4).Reverse();

        return bytes;
    }

    private static List<byte> EncodePeaks(List<Peak> peaks)
    {
        var encoded = new List<byte>(peaks.Count * 5);
        uint previousFrame = 0;

        foreach (var peak in peaks)
        {
            var delta = peak.Frame - previousFrame;
            if (delta >= FrameEscape)
            {
                encoded.Add(FrameEscape);
                AddUInt32(encoded, peak.Frame);
                delta = 0;
            }

            encoded.Add((byte)delta);
            AddUInt16(encoded, peak.Magnitude);
            AddUInt16(encoded, peak.RefinedBin);
            previousFrame = peak.Frame;
        }

        return encoded;
    }

    private static void AddUInt32(List<byte> target, uint value)
    {
        target.Add((byte)value);
        target.Add((byte)(value >> 8));
        target.Add((byte)(value >> 16));
        target.Add((byte)(value >> 24));
    }

    private static void AddUInt16(List<byte> target, ushort value)
    {
        target.Add((byte)value);
        target.Add((byte)(value >> 8));
    }

    private static readonly uint[] CrcTable = CreateCrcTable();

    private static uint[] CreateCrcTable()
    {
        var table = new uint[256];
        for (uint i = 0; i < 256; i++)
        {
            var value = i;
            for (var bit = 0; bit < 8; bit++)
                value = (value & 1) != 0 ? 0xEDB88320u ^ (value >> 1) : value >> 1;
            table[i] = value;
        }
        return table;
    }

    private static uint Crc32(ReadOnlySpan<byte> data)
    {
        var crc = 0xFFFFFFFFu;
        foreach (var b in data)
            crc = CrcTable[(crc ^ b) & 0xFF] ^ (crc >> 8);
        return crc ^ 0xFFFFFFFFu;
    }
}
