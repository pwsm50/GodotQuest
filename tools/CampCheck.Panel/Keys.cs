using System.Security.Cryptography;
using System.Text;

namespace CampCheck.Panel;

/// <summary>The panel's own key for Amazon. It is kept outside the project, and on Windows only this Windows account can read it.</summary>
internal static class Keys
{
    private static string File => Path.Combine(Environment.GetEnvironmentVariable("EQ_PANEL_FOLDER") ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "CampCheck"), "panel-key.bin");

    internal static (string Id, string Secret)? Read()
    {
        try
        {
            byte[] bytes = System.IO.File.ReadAllBytes(File);
            if (OperatingSystem.IsWindows()) bytes = ProtectedData.Unprotect(bytes, null, DataProtectionScope.CurrentUser);
            return Encoding.UTF8.GetString(bytes).Split('\n') is [var id, var secret] ? (id, secret) : null;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or CryptographicException) { return null; }
    }

    internal static void Write(string id, string secret)
    {
        byte[] bytes = Encoding.UTF8.GetBytes(id + "\n" + secret);
        Directory.CreateDirectory(Path.GetDirectoryName(File)!);
        if (OperatingSystem.IsWindows()) bytes = ProtectedData.Protect(bytes, null, DataProtectionScope.CurrentUser);
        System.IO.File.WriteAllBytes(File, bytes);
        if (!OperatingSystem.IsWindows()) System.IO.File.SetUnixFileMode(File, UnixFileMode.UserRead | UnixFileMode.UserWrite);
    }

    internal static void Forget() => System.IO.File.Delete(File);
}
