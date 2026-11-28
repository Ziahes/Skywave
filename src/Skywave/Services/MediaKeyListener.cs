using System.Runtime.InteropServices;

namespace Skywave.Services;

public enum MediaKey
{
    PlayPause = 1,
    Stop = 2,
    Next = 3,
    Previous = 4,
}

/// <summary>
/// Listens for the keyboard's media keys anywhere in Windows, even while Skywave is hidden.
/// Runs its own message loop on a background thread; events are raised on that thread.
/// </summary>
public sealed class MediaKeyListener : IDisposable
{
    private const uint WmHotKey = 0x0312;
    private const uint WmQuit = 0x0012;
    private const uint ModNoRepeat = 0x4000;

    private static readonly (MediaKey Key, uint VirtualKey)[] Keys =
    [
        (MediaKey.PlayPause, 0xB3),
        (MediaKey.Stop, 0xB2),
        (MediaKey.Next, 0xB0),
        (MediaKey.Previous, 0xB1),
    ];

    private readonly Thread _thread;
    private readonly ManualResetEventSlim _started = new();
    private uint _threadId;

    public event EventHandler<MediaKey>? KeyPressed;

    public MediaKeyListener()
    {
        _thread = new Thread(Run) { IsBackground = true, Name = "Skywave media keys" };
        _thread.Start();
        _started.Wait(TimeSpan.FromSeconds(2));
    }

    private void Run()
    {
        _threadId = GetCurrentThreadId();

        // If another app (such as Spotify) already owns a key, registering it fails and that key is skipped.
        foreach (var (key, virtualKey) in Keys)
            RegisterHotKey(IntPtr.Zero, (int)key, ModNoRepeat, virtualKey);

        // Make sure the thread has a message queue before Dispose can post WM_QUIT to it.
        PeekMessage(out _, IntPtr.Zero, 0, 0, 0);
        _started.Set();

        while (GetMessage(out var message, IntPtr.Zero, 0, 0) > 0)
        {
            if (message.Message == WmHotKey)
            {
                var id = (int)message.WParam.ToUInt32();
                if (Enum.IsDefined(typeof(MediaKey), id))
                    KeyPressed?.Invoke(this, (MediaKey)id);
            }
        }

        foreach (var (key, _) in Keys)
            UnregisterHotKey(IntPtr.Zero, (int)key);
    }

    public void Dispose()
    {
        if (_threadId != 0)
            PostThreadMessage(_threadId, WmQuit, UIntPtr.Zero, IntPtr.Zero);

        _thread.Join(TimeSpan.FromSeconds(1));
        _started.Dispose();
    }

    // Filled in by Windows through P/Invoke, which the compiler cannot see.
#pragma warning disable CS0649, CS0169
    [StructLayout(LayoutKind.Sequential)]
    private struct NativeMessage
    {
        public IntPtr Window;
        public uint Message;
        public UIntPtr WParam;
        public IntPtr LParam;
        public uint Time;
        public int PointX;
        public int PointY;
    }
#pragma warning restore CS0649, CS0169

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool RegisterHotKey(IntPtr window, int id, uint modifiers, uint virtualKey);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool UnregisterHotKey(IntPtr window, int id);

    [DllImport("user32.dll")]
    private static extern int GetMessage(out NativeMessage message, IntPtr window, uint filterMin, uint filterMax);

    [DllImport("user32.dll")]
    private static extern bool PeekMessage(out NativeMessage message, IntPtr window, uint filterMin, uint filterMax, uint remove);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool PostThreadMessage(uint threadId, uint message, UIntPtr wParam, IntPtr lParam);

    [DllImport("kernel32.dll")]
    private static extern uint GetCurrentThreadId();
}
