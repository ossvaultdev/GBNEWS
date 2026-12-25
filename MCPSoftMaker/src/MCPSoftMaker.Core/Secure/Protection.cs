using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;

namespace MCPSoftMaker.Core.Secure;

/// <summary>
/// Makes a finished program refuse to run under a debugger and notice when its file has been changed. Call
/// <see cref="Guard"/> at the very start of the program. In a Debug build it does nothing, so you can still
/// debug while you write the program; it acts only in a Release (production) build. MCPSoftMaker fills in
/// <see cref="ExpectedHash"/> and the hidden-string key when it finalizes a project with the security option.
///
/// A managed program cannot keep a true secret from a determined attacker who owns the machine, so the checks
/// here stop casual tampering and ordinary debugging, not a patient reverse-engineer. Pair them with the
/// hardened Release build (no symbols, no debugger support) that MCPSoftMaker writes.
/// </summary>
public static class Protection
{
    /// <summary>The SHA-256 of the program file, written by MCPSoftMaker at finalize time. Empty means "do not check".</summary>
    public const string ExpectedHash = "";

    /// <summary>The key that hides the strings of the program. MCPSoftMaker writes a random one at finalize time.</summary>
    private static readonly byte[] StringKey = Convert.FromHexString("4d4350536f66744d616b65724b6579000000000000000000000000000000000000");

    /// <summary>Checks for a debugger and, when a hash is set, for a change to the program file. Stops the program on a problem.</summary>
    /// <param name="exitOnDebugger">When true, a detected debugger ends the program at once.</param>
    public static void Guard(bool exitOnDebugger = true)
    {
#if DEBUG
        _ = exitOnDebugger;
        return;
#else
        if (exitOnDebugger && DebuggerPresent()) Fail("This program may not be run under a debugger.");
        if (ExpectedHash.Length > 0 && !IntegrityOk()) Fail("This program file has been changed.");
#endif
    }

    /// <summary>True when a debugger is watching the program, by every sign the platform offers.</summary>
    public static bool DebuggerPresent()
    {
        if (System.Diagnostics.Debugger.IsAttached || System.Diagnostics.Debugger.IsLogging()) return true;
        try
        {
            if (OperatingSystem.IsWindows()) return IsDebuggerPresent();
            if (OperatingSystem.IsLinux())
            {
                foreach (var line in File.ReadLines("/proc/self/status"))
                    if (line.StartsWith("TracerPid:", StringComparison.Ordinal))
                        return line["TracerPid:".Length..].Trim() is not ("0" or "");
            }
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or PlatformNotSupportedException)
        {
            // When the sign cannot be read, fall back to the managed checks only.
        }
        return false;
    }

    /// <summary>True when the program file still has the hash written at finalize time.</summary>
    public static bool IntegrityOk()
    {
        if (ExpectedHash.Length == 0) return true;
        var path = Assembly.GetEntryAssembly()?.Location;
        // A single-file program reports no location: there is nothing to hash here, so do not block it.
        if (string.IsNullOrEmpty(path) || !File.Exists(path)) return true;
        using var stream = File.OpenRead(path);
        var hash = Convert.ToHexStringLower(SHA256.HashData(stream));
        return CryptographicOperations.FixedTimeEquals(Encoding.ASCII.GetBytes(hash), Encoding.ASCII.GetBytes(ExpectedHash.ToLowerInvariant()));
    }

    /// <summary>Reveals a string that MCPSoftMaker's obfuscator hid in the source. Do not call it yourself.</summary>
    public static string Hidden(string encoded)
    {
        var data = Convert.FromBase64String(encoded);
        var result = new byte[data.Length];
        for (var i = 0; i < data.Length; i++) result[i] = (byte)(data[i] ^ StringKey[i % StringKey.Length]);
        return Encoding.UTF8.GetString(result);
    }

    private static void Fail(string message)
    {
        try { Console.Error.WriteLine(message); } catch (IOException) { }
        Environment.FailFast(message);
    }

    [DllImport("kernel32.dll", SetLastError = false)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool IsDebuggerPresent();
}
