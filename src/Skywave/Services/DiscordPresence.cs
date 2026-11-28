using System.Buffers.Binary;
using System.IO.Pipes;
using System.Text;
using System.Text.Json.Nodes;

namespace Skywave.Services;

/// <summary>What Discord should show while a station is playing.</summary>
public sealed record PresenceInfo(string StationName, string? Song, string? LogoUrl, DateTimeOffset StartedAt);

/// <summary>
/// Shows "Listening to Skywave" on the user's Discord profile through Discord's local IPC pipe.
/// Everything runs on a background task: if Discord is closed, it quietly retries later.
/// </summary>
public sealed class DiscordPresence : IDisposable
{
    private const int OpHandshake = 0;
    private const int OpFrame = 1;
    private const int ActivityTypeListening = 2;
    private static readonly TimeSpan RetryDelay = TimeSpan.FromSeconds(15);
    private static readonly TimeSpan MinUpdateGap = TimeSpan.FromSeconds(2);

    private readonly string _clientId;
    private readonly CancellationTokenSource _cts = new();
    private readonly SemaphoreSlim _signal = new(0);
    private readonly object _lock = new();
    private readonly Task _loop;

    private NamedPipeClientStream? _pipe;
    private PresenceInfo? _desired;
    private bool _enabled;
    private bool _dirty = true;
    private DateTime _lastSent = DateTime.MinValue;

    public DiscordPresence(string clientId)
    {
        _clientId = clientId;
        _loop = Task.Run(() => RunAsync(_cts.Token));
    }

    public void SetEnabled(bool enabled)
    {
        lock (_lock)
        {
            if (_enabled == enabled)
                return;
            _enabled = enabled;
            _dirty = true;
        }

        _signal.Release();
    }

    /// <summary>Sets what to show, or null to clear the activity.</summary>
    public void Update(PresenceInfo? info)
    {
        lock (_lock)
        {
            if (Equals(_desired, info))
                return;
            _desired = info;
            _dirty = true;
        }

        _signal.Release();
    }

    private async Task RunAsync(CancellationToken token)
    {
        while (!token.IsCancellationRequested)
        {
            try
            {
                await _signal.WaitAsync(RetryDelay, token);
            }
            catch (OperationCanceledException)
            {
                break;
            }

            bool enabled, dirty;
            PresenceInfo? desired;
            lock (_lock)
            {
                enabled = _enabled;
                dirty = _dirty;
                desired = _desired;
            }

            try
            {
                if (!enabled)
                {
                    if (_pipe is not null)
                    {
                        await SendActivityAsync(null, token);
                        Disconnect();
                    }

                    lock (_lock)
                        _dirty = false;
                    continue;
                }

                if (_pipe is null)
                {
                    if (!await ConnectAsync(token))
                        continue;
                    dirty = true;
                }

                if (!dirty)
                    continue;

                // Discord limits how often the activity can change.
                var wait = MinUpdateGap - (DateTime.UtcNow - _lastSent);
                if (wait > TimeSpan.Zero)
                    await Task.Delay(wait, token);

                lock (_lock)
                {
                    desired = _desired;
                    _dirty = false;
                }

                await SendActivityAsync(desired, token);
                _lastSent = DateTime.UtcNow;
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch
            {
                // Discord was closed or restarted: try again later.
                Disconnect();
                lock (_lock)
                    _dirty = true;
            }
        }
    }

    private async Task<bool> ConnectAsync(CancellationToken token)
    {
        for (var i = 0; i < 10; i++)
        {
            var pipe = new NamedPipeClientStream(".", $"discord-ipc-{i}", PipeDirection.InOut, PipeOptions.Asynchronous);
            try
            {
                await pipe.ConnectAsync(500, token);

                var handshake = new JsonObject { ["v"] = 1, ["client_id"] = _clientId };
                await WriteFrameAsync(pipe, OpHandshake, handshake, token);
                await ReadFrameAsync(pipe, token); // READY

                _pipe = pipe;
                _ = DrainAsync(pipe, token);
                return true;
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested)
            {
                await pipe.DisposeAsync();
                throw;
            }
            catch
            {
                await pipe.DisposeAsync();
            }
        }

        return false;
    }

    /// <summary>Reads Discord's replies so the pipe never fills up; a failure means Discord went away.</summary>
    private async Task DrainAsync(NamedPipeClientStream pipe, CancellationToken token)
    {
        try
        {
            while (!token.IsCancellationRequested && pipe.IsConnected)
                await ReadFrameAsync(pipe, token);
        }
        catch
        {
            // Handled by the main loop on its next write.
        }
    }

    private async Task SendActivityAsync(PresenceInfo? info, CancellationToken token)
    {
        if (_pipe is null)
            return;

        var args = new JsonObject { ["pid"] = Environment.ProcessId };
        if (info is not null)
            args["activity"] = BuildActivity(info);

        var command = new JsonObject
        {
            ["cmd"] = "SET_ACTIVITY",
            ["args"] = args,
            ["nonce"] = Guid.NewGuid().ToString(),
        };

        await WriteFrameAsync(_pipe, OpFrame, command, token);
    }

    private static JsonObject BuildActivity(PresenceInfo info)
    {
        var station = Fit(info.StationName) ?? "Skywave";
        var song = Fit(info.Song);

        var assets = new JsonObject
        {
            ["large_image"] = info.LogoUrl ?? "skywave",
            ["large_text"] = station,
        };
        if (info.LogoUrl is not null)
        {
            assets["small_image"] = "skywave";
            assets["small_text"] = "Skywave";
        }

        var activity = new JsonObject
        {
            ["type"] = ActivityTypeListening,
            ["details"] = song ?? station,
            ["timestamps"] = new JsonObject { ["start"] = info.StartedAt.ToUnixTimeSeconds() },
            ["assets"] = assets,
        };
        if (song is not null)
            activity["state"] = station;

        return activity;
    }

    /// <summary>Discord accepts texts between 2 and 128 characters.</summary>
    private static string? Fit(string? text)
    {
        var value = text?.Trim();
        if (string.IsNullOrEmpty(value))
            return null;
        if (value.Length < 2)
            value += " ";
        return value.Length > 128 ? value[..127] + "…" : value;
    }

    private static async Task WriteFrameAsync(Stream pipe, int opcode, JsonNode payload, CancellationToken token)
    {
        var body = Encoding.UTF8.GetBytes(payload.ToJsonString());
        var frame = new byte[8 + body.Length];
        BinaryPrimitives.WriteInt32LittleEndian(frame.AsSpan(0, 4), opcode);
        BinaryPrimitives.WriteInt32LittleEndian(frame.AsSpan(4, 4), body.Length);
        body.CopyTo(frame, 8);

        await pipe.WriteAsync(frame, token);
        await pipe.FlushAsync(token);
    }

    private static async Task ReadFrameAsync(Stream pipe, CancellationToken token)
    {
        var header = new byte[8];
        await pipe.ReadExactlyAsync(header, token);

        var length = BinaryPrimitives.ReadInt32LittleEndian(header.AsSpan(4, 4));
        if (length is < 0 or > 1024 * 1024)
            throw new IOException("Unexpected Discord frame.");

        var body = new byte[length];
        await pipe.ReadExactlyAsync(body, token);
    }

    private void Disconnect()
    {
        _pipe?.Dispose();
        _pipe = null;
    }

    public void Dispose()
    {
        // Clear the activity right away so the profile does not keep showing Skywave.
        try
        {
            if (_pipe is not null)
                SendActivityAsync(null, CancellationToken.None).Wait(TimeSpan.FromMilliseconds(500));
        }
        catch
        {
            // Discord may already be gone.
        }

        _cts.Cancel();
        try
        {
            _loop.Wait(TimeSpan.FromSeconds(1));
        }
        catch
        {
            // The loop ends on cancellation.
        }

        Disconnect();
        _cts.Dispose();
        _signal.Dispose();
    }
}
