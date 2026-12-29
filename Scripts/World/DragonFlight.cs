using System.Collections.Concurrent;
using System.Text.Json;
using System.Text.Json.Serialization;
using CampCheck.Game;
using CampCheck.Game.Content;
using Godot;

namespace CampCheck.World;

/// <summary>
/// How the old dragons fly. EverQuest's model cannot, so these movements were made for this game: only turns of its bones, for the same
/// skeleton. tools/dragon-flight writes DragonFlight.json. docs/reference/dragon-flight.md.
/// </summary>
internal static class DragonFlight
{
    private const string Library = "flight";
    internal const string Model = "dra";
    internal const string Hover = Library + "/hover", Fly = Library + "/fly", Glide = Library + "/glide", Breath = Library + "/breath", Strike = Library + "/strike", Flinch = Library + "/flinch";

    internal sealed class Moves
    {
        [JsonPropertyName("fps")] public float Fps { get; set; } = 30f;
        [JsonPropertyName("loop")] public bool Loops { get; set; }
        /// <summary>Four numbers for each frame, or four in all for a bone that stays as it is. 32767 is one.</summary>
        [JsonPropertyName("bones")] public Dictionary<string, short[]> Bones { get; set; } = [];
        /// <summary>How the hips move, in EverQuest's feet, for each frame.</summary>
        [JsonPropertyName("sway")] public float[]? Sway { get; set; }
        /// <summary>The same for a way out of a lair, which the game adds itself: ahead, up and to the side.</summary>
        [JsonPropertyName("travel")] public float[]? Travel { get; set; }
        /// <summary>Where the way out begins and the hole that it leads to, in feet of the zone's file.</summary>
        [JsonPropertyName("from")] public float[]? From { get; set; }
        [JsonPropertyName("toward")] public float[]? Toward { get; set; }
        /// <summary>When the great beat of the wings comes that carries them out.</summary>
        [JsonPropertyName("beat")] public float Beat { get; set; }

        internal int Frames => (Travel ?? Sway)!.Length / 3;
        internal float Seconds => (Frames - 1) / Fps;

        /// <summary>How far the way out has led after so many seconds, in feet.</summary>
        internal Vector3 TravelAt(float seconds)
        {
            float at = Math.Clamp(seconds * Fps, 0f, Frames - 1);
            int i = Math.Min((int)at, Frames - 2);
            Vector3 Of(int k) => new(Travel![k * 3], Travel[k * 3 + 1], Travel[k * 3 + 2]);
            return Of(i).Lerp(Of(i + 1), at - i);
        }
    }

    private static readonly Lazy<Dictionary<string, Moves>> All = new(() =>
    {
        using var stream = typeof(DragonFlight).Assembly.GetManifestResourceStream("DragonFlight.json") ?? throw new InvalidDataException("DragonFlight.json is not embedded.");
        return JsonSerializer.Deserialize<Dictionary<string, Moves>>(stream)!;
    });
    private static readonly ConcurrentDictionary<string, AnimationLibrary> Libraries = new();

    internal static Moves Of(string name) => All.Value[name];
    /// <summary>Reads the file ahead of time. Any thread may do this.</summary>
    internal static void Warm() => _ = All.Value;

    /// <summary>The way out of a dragon's lair, and which zone that is.</summary>
    internal static (string Clip, string Zone) EscapeOf(int type) => type == ArenaFight.Vox ? ("escape_vox", "permafrost") : ("escape_naggy", "soldungb");

    /// <summary>Gives a dragon's body these movements. False when it has other bones.</summary>
    internal static bool Teach(AnimationPlayer player, Skeleton3D? body)
    {
        if (body == null || body.FindBone("pe") < 0 || body.FindBone("w23r") < 0 || !player.HasAnimation("p01")) return false;
        if (player.HasAnimationLibrary(Library)) return true;
        string path = player.GetNode(player.RootNode).GetPathTo(body);
        player.AddAnimationLibrary(Library, Libraries.GetOrAdd(path, _ => Build(player.GetAnimation("p01"), body, path)));
        return true;
    }

    /// <param name="standing">The model's own idle movement, which says where the bones sit and how big they are.</param>
    private static AnimationLibrary Build(Animation standing, Skeleton3D body, string path)
    {
        var library = new AnimationLibrary();
        var hips = new NodePath($"{path}:pe");
        Vector3 rest = body.GetBoneRest(body.FindBone("pe")).Origin;
        int own = standing.FindTrack(hips, Animation.TrackType.Position3D);
        if (own >= 0) rest = standing.PositionTrackInterpolate(own, 0);
        foreach (var (name, moves) in All.Value)
        {
            var clip = new Animation { Length = moves.Seconds, LoopMode = moves.Loops ? Animation.LoopModeEnum.Linear : Animation.LoopModeEnum.None };
            foreach (var (bone, turns) in moves.Bones)
            {
                if (body.FindBone(bone) < 0) continue;
                int track = clip.AddTrack(Animation.TrackType.Rotation3D);
                clip.TrackSetPath(track, $"{path}:{bone}");
                for (int k = 0; k * 4 < turns.Length; k++)
                    clip.RotationTrackInsertKey(track, k / moves.Fps, new Quaternion(turns[k * 4], turns[k * 4 + 1], turns[k * 4 + 2], turns[k * 4 + 3]).Normalized());
            }
            for (int t = 0; t < standing.GetTrackCount(); t++)
            {
                var kind = standing.TrackGetType(t);
                var of = standing.TrackGetPath(t);
                if (kind is not (Animation.TrackType.Position3D or Animation.TrackType.Scale3D) || kind == Animation.TrackType.Position3D && of == hips) continue;
                int track = clip.AddTrack(kind);
                clip.TrackSetPath(track, of);
                if (kind == Animation.TrackType.Position3D) clip.PositionTrackInsertKey(track, 0, standing.PositionTrackInterpolate(t, 0));
                else clip.ScaleTrackInsertKey(track, 0, standing.ScaleTrackInterpolate(t, 0));
            }
            int sway = clip.AddTrack(Animation.TrackType.Position3D);
            clip.TrackSetPath(sway, hips);
            for (int k = 0; k < (moves.Sway == null ? 1 : moves.Frames); k++)
                clip.PositionTrackInsertKey(sway, k / moves.Fps, rest + (moves.Sway is { } s ? new Vector3(s[k * 3], s[k * 3 + 1], s[k * 3 + 2]) : Vector3.Zero));
            library.AddAnimation(name, clip);
        }
        return library;
    }
}
