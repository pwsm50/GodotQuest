using System.IO.Compression;
using System.Runtime.InteropServices;
using Godot;

namespace CampCheck.Net;

// What a host should not have to think about: daily backups, a computer that stays awake, and ending for an update.
internal sealed partial class GameServer
{
    private const double BackupSeconds = 24 * 3600;
    private const int BackupsKept = 7;
    private const string BackupFolder = "backups";
    /// <summary>tools/setup/setup.nsi writes this file when a newer version is to be installed.</summary>
    private const string UpdateFileName = "stop-for-update";
    private string UpdateFile => Path.Combine(_store.Folder, UpdateFileName);
    private double _nextBackup;
    private Task _backup = Task.CompletedTask;

    /// <summary>Everything except the zones, which can be prepared again. The first one is made when the server starts.</summary>
    private void Backup()
    {
        _store.ForgetTraces();
        _nextBackup = Now + BackupSeconds;
        string folder = _store.Folder;
        _backup = _backup.ContinueWith(_ =>
        {
            string into = Path.Combine(folder, BackupFolder), file = Path.Combine(into, $"server-{DateTime.Now:yyyy-MM-dd-HHmmss}.zip"), draft = file + ".tmp";
            try
            {
                Directory.CreateDirectory(into);
                int count = 0;
                using (var zip = ZipFile.Open(draft, ZipArchiveMode.Create))
                    foreach (string path in Directory.EnumerateFiles(folder, "*", SearchOption.AllDirectories))
                    {
                        string name = Path.GetRelativePath(folder, path).Replace('\\', '/');
                        if (name.StartsWith(WorldFolder + "/") || name.StartsWith(BackupFolder + "/") || name.EndsWith(".tmp")
                            // Private tells must be gone when their player takes them back.
                            || name.StartsWith(ServerStore.SharedTellsFile)) continue;
                        // Saves replace whole files, so what is read here is never half of one.
                        byte[] bytes;
                        try
                        {
                            // Letting others replace the file meanwhile keeps the server's own saves going on Windows.
                            using var read = new FileStream(path, FileMode.Open, System.IO.FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
                            bytes = new byte[read.Length];
                            read.ReadExactly(bytes);
                        }
                        // Deleted or replaced since the folder was listed. The rest is still worth a backup.
                        catch (Exception ex) when (ex is IOException && !File.Exists(path)) { continue; }
                        using var entry = zip.CreateEntry(name).Open();
                        entry.Write(bytes);
                        count++;
                    }
                File.Move(draft, file, true);
                foreach (string old in Directory.GetFiles(into, "server-*.zip").Order().SkipLast(BackupsKept)) File.Delete(old);
                _due.Enqueue(() => Log($"Backup of {count} files: {file}"));
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                try { File.Delete(draft); } catch (IOException) { }
                _due.Enqueue(() => Log("The backup did not work: " + ex.Message));
            }
        });
    }

    [DllImport("kernel32.dll")]
    private static extern uint SetThreadExecutionState(uint state);

    /// <summary>Windows does not go to sleep by itself while the server runs. The screen may turn off, and the lid still counts.</summary>
    private static void StayAwake()
    {
        const uint always = 0x80000000, system = 1;
        if (OperatingSystem.IsWindows()) SetThreadExecutionState(always | system);
    }
}
