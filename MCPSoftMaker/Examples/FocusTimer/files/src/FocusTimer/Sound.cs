using System.Runtime.InteropServices;

namespace FocusTimer;

/// <summary>The sound of the system, without any file to install.</summary>
internal static class Sound
{
    public static void Play()
    {
        if (OperatingSystem.IsWindows()) MessageBeep(0x40);
        else Console.Write('\a');
    }

    [DllImport("user32.dll")]
    private static extern bool MessageBeep(uint type);
}
