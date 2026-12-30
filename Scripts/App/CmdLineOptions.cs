using System.Globalization;

namespace CampCheck;

/// <summary>Runtime options passed after Godot's "--" separator (or with the Benchmark scene).</summary>
public sealed class CmdLineOptions
{
    public bool Benchmark { get; set; }
    public bool SelfTest { get; set; }
    public bool Fullscreen { get; set; }
    public bool NoQuit { get; set; }
    public bool SkipMenu { get; set; }
    /// <summary>The login page also offers the private world and servers by address. Only in the project.</summary>
    public bool Private { get; set; }
    public bool VisualTest { get; set; }
    public bool Help { get; set; }
    public bool AssetAudit { get; set; }
    public bool Shadows { get; set; } = true;
    public bool Vsync { get; set; }
    public bool MobsSpecified { get; set; }
    public int Mobs { get; set; } = 500;
    public int NearLimit { get; set; } = 16;
    public float NearDistance { get; set; } = 85f;
    public float Duration { get; set; } = 20f;
    public float Warmup { get; set; } = 2.5f;
    public float QuitDelay { get; set; } = 5f;
    public string? Zone { get; set; }
    public string? Cache { get; set; }
    public string? Assets { get; set; }
    public string? ReportPath { get; set; }
    /// <summary>Run as the server for online play, without a window. docs/reference/online.md.</summary>
    public bool Server { get; set; }
    public bool LoginServer { get; set; }
    public bool LoginCheck { get; set; }
    public string? ServerData { get; set; }
    public int? Port { get; set; }
    /// <summary>Gather the zones for a server in this folder and quit.</summary>
    public string? ServerFiles { get; set; }

    /// <summary>Read these EverQuest folders (separated by ;) for the game and quit.</summary>
    public string? Prepare { get; set; }
    public string? PrepareOnly { get; set; }
    public string? AssetList { get; set; }
    public string? AssetCheck { get; set; }

    public const int DefaultMobCount = 500;

    public static CmdLineOptions Parse(string[] args)
    {
        var o = new CmdLineOptions();
        for (int i = 0; i < args.Length; i++)
        {
            string arg = args[i];
            if (arg is "-h" or "--help" or "/?") { o.Help = true; continue; }
            if (!arg.StartsWith("--")) throw new ArgumentException($"Unexpected argument '{arg}'. Use --help.");
            string key = arg[2..];
            string? inlineValue = null;
            int eq = key.IndexOf('=');
            if (eq >= 0) { inlineValue = key[(eq + 1)..]; key = key[..eq]; }
            string Key() => key.ToLowerInvariant();

            string? TakeValue()
            {
                if (inlineValue != null) return inlineValue;
                if (i + 1 < args.Length && !args[i + 1].StartsWith("--")) return args[++i];
                return null;
            }

            switch (Key())
            {
                case "benchmark": o.Benchmark = ParseOptionalBool(inlineValue, true, "--benchmark"); break;
                case "self-test": o.SelfTest = ParseOptionalBool(inlineValue, true, "--self-test"); break;
                case "asset-audit": o.AssetAudit = ParseOptionalBool(inlineValue, true, "--asset-audit"); break;
                case "fullscreen": o.Fullscreen = ParseOptionalBool(inlineValue, true, "--fullscreen"); break;
                case "no-quit": o.NoQuit = ParseOptionalBool(inlineValue, true, "--no-quit"); break;
                case "skip-menu": o.SkipMenu = ParseOptionalBool(inlineValue, true, "--skip-menu"); break;
                case "private" when ProjectCopy.Is: o.Private = true; break;
                case "visual-test": o.VisualTest = true; break;
                case "shadows": o.Shadows = ParseBool(Require("shadows", TakeValue()), "--shadows"); break;
                case "vsync": o.Vsync = ParseBool(Require("vsync", TakeValue()), "--vsync"); break;
                case "mobs":
                    o.Mobs = Math.Clamp((int)ParseFloat("mobs", TakeValue()), 1, 500);
                    o.MobsSpecified = true;
                    break;
                case "near": o.NearLimit = Math.Clamp((int)ParseFloat("near", TakeValue()), 0, 64); break;
                case "near-distance": o.NearDistance = MathF.Max(1f, ParseFloat("near-distance", TakeValue())); break;
                case "duration": o.Duration = MathF.Max(0.2f, ParseFloat("duration", TakeValue())); break;
                case "warmup": o.Warmup = MathF.Max(0f, ParseFloat("warmup", TakeValue())); break;
                case "quit-delay": o.QuitDelay = MathF.Max(0f, ParseFloat("quit-delay", TakeValue())); break;
                case "zone": o.Zone = TakeValue(); break;
                case "cache": o.Cache = TakeValue(); break;
                case "assets": o.Assets = TakeValue(); break;
                case "server": o.Server = true; break;
                case "login-server": o.LoginServer = true; break;
                case "login-check": o.LoginCheck = true; break;
                case "server-data": o.ServerData = Require("server-data", TakeValue()); break;
                case "server-files": o.ServerFiles = Require("server-files", TakeValue()); break;
                case "prepare": o.Prepare = Require("prepare", TakeValue()); break;
                case "asset-list": o.AssetList = Require("asset-list", TakeValue()); break;
                case "asset-check": o.AssetCheck = Require("asset-check", TakeValue()); break;
                case "prepare-only": o.PrepareOnly = Require("prepare-only", TakeValue()); break;
                case "port": o.Port = Math.Clamp((int)ParseFloat("port", TakeValue()), 1, 65535); break;
                case "report": o.ReportPath = TakeValue(); break;
                default: throw new ArgumentException($"Unknown option '--{key}'. Use --help.");
            }
        }
        return o;
    }

    public static string Usage => """
EverQuest - Godot runtime options (put these after '--' on the Godot command line)

Main.tscn starts at the classic main menu / character creation screen, then loads the chosen race/class
guild hall. In game: W/S move, A/D turn, Ctrl+A/D strafe, Space jump, Shift walk, hold left+right mouse
to move forward, A/D turn character + camera unless left mouse is held, right-drag snaps character to camera forward,
left-drag turns only the camera (cursor hides and returns where it started), wheel zoom. Tab / click target,
Q or F auto-attack, H talk, 1-0/-/= abilities, E character sheet, V spell book, J quest journal, M world map,
K UI edit mode, X sit, Z crouch, Escape menu (Options sliders + Copy Diagnostics + Telemetry). Benchmark.tscn runs the Phase 0 performance gate
(camera-only, no player).

  --benchmark            Run the fixed benchmark after loading (Main scene).
  --self-test            Load the cache headlessly, tick the simulation, validate, then quit.
  --asset-audit          Audit the local EQ asset folder, write <cache>/asset-audit.txt, then quit.
  --skip-menu            Skip the main menu and start with a default Wood Elf Warrior (testing/quick start).
  --private              The login page also offers this computer's private world and servers by address (project only).
  --visual-test          Capture title, creation, world, Escape and character screens, then exit.
  --zone <code>          Converted zone code in the cache (default: last baked zone).
  --cache <dir>          Local cache root (default: CAMPCHECK_GODOT_CACHE or godot-cache beside the default eq-assets).
  --assets <dir>         EQ asset root used to resolve the near mob glTF (default: CAMPCHECK_EQ_ASSETS or eq-files/eq-assets in the project, or %APPDATA%\CampCheck\eq-assets).
  --mobs <1..500>        Mob count (default 500, the top of the Phase 0 gate range).
  --near <0..64>         Maximum skinned near mobs (default 16); all remaining mobs use the far MultiMesh LOD.
  --near-distance <m>    Near-mob distance cap in meters (default 85).
  --duration <s>         Benchmark sampling time after warmup (default 20).
  --warmup <s>           Benchmark warmup before sampling (default 2.5).
  --shadows <on|off>     Directional shadows (default on).
  --vsync <on|off>       VSync (default off, so FPS is not capped at the display refresh rate).
  --fullscreen           Use fullscreen instead of the 3440x1440 window.
  --no-quit              Keep the benchmark window open after the report is written.
  --report <file>        Extra path for the benchmark JSON report.
  --server               Run as the server for online play. Use it with Godot's own --headless.
  --server-data <dir>    Where the server keeps accounts and characters (default: "server" in the save folder).
  --login-server         Run as the login for several servers. Takes --server-data and --port too.
  --login-check          Ask the login server of login.json for an answer, say what came back, and quit.
  --server-files <dir>   Gather the converted zones that a server on another computer needs, then quit.
  --prepare <dir;dir>    Read these EverQuest installations into the asset folder without a window, then quit.
  --prepare-only <a,b>   With --prepare: only these archives, for a try.
  --asset-list <file>    Write the names, sizes and checksums of all EverQuest and prepared files of this computer, then quit.
  --asset-check <dir>    Compare a folder with the list in the game, then quit.
  --port <1..65535>      UDP port of the server, in place of the one in server.json.
  -h, --help             Show this help.

Examples (arguments after -- go to the game):
  Godot_v4.8-stable_mono_win64.exe --path . res://Scenes/Benchmark.tscn -- --mobs 500
  Godot_v4.8-stable_mono_win64.exe --path . -- --benchmark --vsync off --shadows on
  Godot_v4.8-stable_mono_win64.exe --path . -- --skip-menu --zone gfaydark
""";

    private static string Require(string key, string? value)
        => string.IsNullOrWhiteSpace(value) ? throw new ArgumentException($"--{key} needs a value.") : value;

    private static float ParseFloat(string key, string? value)
    {
        if (!float.TryParse(Require(key, value), NumberStyles.Float, CultureInfo.InvariantCulture, out float result) || float.IsNaN(result))
            throw new ArgumentException($"--{key} needs a number.");
        return result;
    }

    private static bool ParseBool(string value, string key)
    {
        switch (value.Trim().ToLowerInvariant())
        {
            case "on": case "true": case "1": case "yes": return true;
            case "off": case "false": case "0": case "no": return false;
            default: throw new ArgumentException($"{key} expects on or off.");
        }
    }

    private static bool ParseOptionalBool(string? value, bool fallback, string key)
        => string.IsNullOrWhiteSpace(value) ? fallback : ParseBool(value, key);
}
