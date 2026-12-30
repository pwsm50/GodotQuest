using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using CampCheck.Game;
using Godot;

namespace CampCheck.Net;

/// <summary>
/// Whom this computer remembers at the common login. Never a password: a key that the login gave this computer, which ends with a new password,
/// a ban or 90 days without use. Windows encrypts it for the player's own Windows account, so a copy of the file is worth nothing elsewhere.
/// </summary>
internal sealed record KeptLogin(string Account, string Key)
{
    private sealed class Saved
    {
        public string Account { get; set; } = "";
        public string Key { get; set; } = "";
    }

    internal const string FileName = "login-kept.json";
    private static string Where => Path.Combine(KnownServer.Folder, FileName);

    internal static KeptLogin? Read()
    {
        try
        {
            if (!File.Exists(Where) || JsonSerializer.Deserialize<Saved>(File.ReadAllText(Where)) is not { Account: not "", Key: not "" } saved) return null;
            return Turn(Convert.FromBase64String(saved.Key), hide: false) is { } key ? new(saved.Account, Encoding.UTF8.GetString(key)) : null;
        }
        catch (Exception ex) when (ex is JsonException or FormatException or IOException or UnauthorizedAccessException) { GD.PushWarning("The remembered login could not be read: " + ex.Message); return null; }
    }

    internal static void Write(string account, string key)
    {
        try
        {
            if (Turn(Encoding.UTF8.GetBytes(key), hide: true) is not { } hidden) { Forget(); return; }
            WorldSave.Store(KnownServer.Folder, Path.GetFileNameWithoutExtension(FileName), JsonSerializer.Serialize(new Saved { Account = account, Key = Convert.ToBase64String(hidden) }));
            if (!OperatingSystem.IsWindows()) File.SetUnixFileMode(Where, UnixFileMode.UserRead | UnixFileMode.UserWrite);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { GD.PushWarning("The login could not be remembered: " + ex.Message); }
    }

    internal static void Forget()
    {
        try { foreach (string file in new[] { Where, Where + ".bak" }) File.Delete(file); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { GD.PushWarning("The remembered login could not be deleted: " + ex.Message); }
    }

    // ------------------------------------------------------------------------------------------------ the encryption of Windows

    [StructLayout(LayoutKind.Sequential)]
    private struct Blob
    {
        internal int Size;
        internal IntPtr Data;
    }

    private const int NoWindows = 1;

    [DllImport("crypt32.dll", SetLastError = true)]
    private static extern bool CryptProtectData(ref Blob plain, IntPtr about, IntPtr entropy, IntPtr reserved, IntPtr prompt, int flags, out Blob hidden);
    [DllImport("crypt32.dll", SetLastError = true)]
    private static extern bool CryptUnprotectData(ref Blob hidden, IntPtr about, IntPtr entropy, IntPtr reserved, IntPtr prompt, int flags, out Blob plain);
    [DllImport("kernel32.dll")]
    private static extern IntPtr LocalFree(IntPtr memory);

    private static byte[]? Turn(byte[] data, bool hide)
    {
        // Elsewhere only the player's own account can read the file.
        if (!OperatingSystem.IsWindows()) return data;
        var from = new Blob { Size = data.Length, Data = Marshal.AllocHGlobal(data.Length) };
        try
        {
            Marshal.Copy(data, 0, from.Data, data.Length);
            if (!(hide ? CryptProtectData(ref from, 0, 0, 0, 0, NoWindows, out var to) : CryptUnprotectData(ref from, 0, 0, 0, 0, NoWindows, out to)))
            {
                GD.PushWarning($"Windows could not {(hide ? "encrypt" : "decrypt")} the remembered login (error {Marshal.GetLastWin32Error()}).");
                return null;
            }
            byte[] result = new byte[to.Size];
            Marshal.Copy(to.Data, result, 0, to.Size);
            LocalFree(to.Data);
            return result;
        }
        finally { Marshal.FreeHGlobal(from.Data); }
    }
}
