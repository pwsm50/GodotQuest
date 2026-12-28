using CampCheck.Game;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.Net;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// Whether a corpse looks like the creature that died: armor of people, colors of bears and all others, and heads.
/// CAMP_CHECK_FEEL_ONLY=corpse with --zone. With a display it takes pictures of real kills instead of going
/// through every look. CAMP_CHECK_CORPSE_PART=1/3 goes through a third of them.
/// </summary>
internal static class CorpseLookChecks
{
    internal static async Task<bool> Run(GameplaySession game, WorldSession world, Func<string, double, Task>? capture)
    {
        bool ok = true;
        void Check(bool good, string text) { GD.Print($"CORPSE {(good ? "ok  " : "FAIL")} {text}"); ok &= good; }
        async Task Frames(int count) { for (int i = 0; i < count; i++) await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame); }
        // Textures, and the shapes of body and head.
        static string Look(Node body) => string.Join(" ", ContentWorldRenderer.BodyTextures(body).Order()) + " | "
            + string.Join(" ", NearMobTemplate.FindAll<MeshInstance3D>(body).Where(m => m.Mesh != null).Select(m => $"{m.Name}:{m.Mesh.GetSurfaceCount()}:{m.Mesh.GetAabb().Size}").Order());

        var player = world.Player!;
        game.Character.DebugUnkillable = true;
        player.InputEnabled = false;
        var (spot, way, ground) = ShadowmanChecks.Clearing(game, world);
        var side = way.Cross(Vector3.Up);
        player.TeleportTo(spot - way * 6.5f - side * 6f);
        foreach (var other in game.Content.Npcs.Where(n => new Vector3(n.WorldX, n.WorldY, n.WorldZ).DistanceTo(spot) < 60).ToArray()) game.Content.Vanish(other);

        int made = 0;
        SpawnedNpc Place(CreatureType type, float along)
        {
            var at = spot + side * along;
            at = ground(at) ?? at;
            var npc = game.SpawnForTest(new NpcDef
            {
                Id = $"debug_corpse_{made++}", RespawnSeconds = float.PositiveInfinity,
                OffsetX = at.X - game.Content.OriginX, OffsetZ = at.Z - game.Content.OriginZ, GroundHintY = at.Y,
            }.As(type, 1));
            npc.Yaw = MathF.Atan2(-way.X, -way.Z);
            return npc;
        }

        var types = ZonePopulation.Codes.Order().SelectMany(z => (ZonePopulation.Load(z) ?? ZonePopulation.LoadQuests(z)).Types.Values).Where(t => !t.Unseen && t.Name.Length > 0).ToList();
        var looks = types.Where(t => t.Texture != 0 || t.Head != 0).DistinctBy(t => (t.Model, t.Texture, t.Head)).OrderBy(t => t.Model).ToList();
        // "2/3" goes through the second third only, so that parts can run side by side.
        if (OS.GetEnvironment("CAMP_CHECK_CORPSE_PART").Split('/') is [var part, var parts]) looks = looks.Where((_, i) => i % int.Parse(parts) == int.Parse(part) - 1).ToList();

        if (capture == null)
        {
            int differ = 0;
            var wrong = new List<string>();
            foreach (var type in looks)
            {
                var npc = Place(type, 0);
                string alive = Look(game.Actors.BodyOf(npc.Id)!);
                // The way it takes to other players.
                using var wire = new MemoryStream();
                new SharedBody { What = Remains.Of(world.ZoneCode, npc).Bare(), Source = npc.Id }.Write(new BinaryWriter(wire));
                wire.Position = 0;
                var seen = SharedBody.Read(new BinaryReader(wire)).What;
                game.Actors.ShowCorpse(seen, true);
                if (Look(game.Actors.CorpseOf(seen.Id)!) != alive) wrong.Add($"{type.Name} ({type.Model} {type.Texture} {type.Head})");
                game.Actors.RemoveCorpse(seen.Id);
                // Without a note of its look it falls back to the plain body, as every corpse did.
                var plain = new Remains { Name = "nobody", Model = type.Model, Height = type.Size };
                game.Actors.ShowCorpse(plain, true);
                if (Look(game.Actors.CorpseOf(plain.Id)!) != alive) differ++;
                game.Actors.RemoveCorpse(plain.Id);
                game.Content.Vanish(npc);
                game.Actors.RemoveActor(npc.Id);
                if (made % 10 == 0) await Frames(1);
            }
            foreach (string w in wrong) GD.Print("CORPSE      " + w);
            Check(wrong.Count == 0 && differ > looks.Count / 5, $"{looks.Count - wrong.Count} of {looks.Count} looks stay the same in death, {differ} of them differ from the plain model");
        }

        CreatureType? Of(string model, int texture) => types.Where(t => t.Model == model && t.Texture == texture).MinBy(t => t.Kind == NpcKind.Mob ? 0 : 1);
        var rows = new (string Name, (string, int)[] Who)[]
        {
            ("people", [("hum", 3), ("baf", 1), ("dwm", 3), ("ham", 2), ("erm", 1), ("ogm", 2), ("daf", 3)]),
            ("more", [("huf", 3), ("elm", 1), ("trm", 1), ("gnm", 2), ("haf", 3), ("him", 3), ("ikm", 2)]),
            ("beasts", [("bea", 0), ("bea", 1), ("bea", 2), ("wol", 1), ("wol", 2), ("ske", 1), ("lim", 1)]),
        };
        Camera3D? camera = null;
        if (capture != null)
        {
            foreach (var window in game.FindChildren("*", "CanvasLayer", true, false).OfType<CanvasLayer>()) window.Hide();
            game.ActionBar.Hide();
            game.Chat.Hide();
            world.Hud.Hide();
            game.Actors.ShowNames = false;
            game.AddChild(camera = new Camera3D { Fov = 60 });
            camera.GlobalPosition = spot - way * 8f + Vector3.Up * 3.5f;
            camera.LookAt(spot + Vector3.Up * .6f);
            camera.MakeCurrent();
        }
        game.Loot.Roll = _ => new(0, [new InventoryItem { Id = "silk_thread", Count = 1 }]);
        foreach (var (name, who) in rows)
        {
            var there = who.Select(w => Of(w.Item1, w.Item2)).OfType<CreatureType>().ToArray();
            var npcs = there.Select((t, i) => Place(t, (i - (there.Length - 1) / 2f) * 2.1f)).ToArray();
            var alive = npcs.Select(n => Look(game.Actors.BodyOf(n.Id)!)).ToArray();
            await Frames(3);
            if (capture != null) await capture($"corpse-{name}-1-alive", .3);
            for (int i = 0; i < npcs.Length; i++)
            {
                int before = game.Loot.Pending.Count;
                // Every other one is nobody's kill.
                bool own = i % 2 == 0;
                if (own) game.Combat.DamageMob(game.MobOf(npcs[i])!, 100000, game.Character.Name);
                else game.Actors.ShowUnclaimedCorpse(npcs[i]);
                var body = own ? game.Loot.Pending.Count > before ? game.Actors.CorpseOf(game.Loot.Pending[^1].Id) : null : game.Actors.UnclaimedCorpseOf(npcs[i].Id);
                Check(body != null && Look(body) == alive[i], $"{there[i].Name} ({there[i].Model} {there[i].Texture}) keeps its look, {(own ? "killed by the player" : "killed by others")}");
                if (!own) { game.Content.Vanish(npcs[i]); game.Actors.RemoveActor(npcs[i].Id); }
            }
            game.LootPanel.Close();
            if (capture != null)
            {
                await capture($"corpse-{name}-2-falling", .5);
                await capture($"corpse-{name}-3-dead", 3);
            }
            // Loaded from a save, with and without the note.
            var saved = System.Text.Json.JsonSerializer.Deserialize<List<Remains>>(System.Text.Json.JsonSerializer.Serialize(game.Loot.Pending))!;
            game.Loot.Restore(saved, game.Loot.Rules);
            Check(saved.Count > 0 && saved.All(c => alive.Contains(Look(game.Actors.CorpseOf(c.Id)!))), "loaded corpses keep their look");
            foreach (var npc in there.Select(t => Place(t, 0)).ToArray()) npcs = [.. npcs, npc];
            foreach (var c in saved) c.Skin = null;
            game.Loot.Restore([.. saved], game.Loot.Rules);
            Check(saved.All(c => alive.Contains(Look(game.Actors.CorpseOf(c.Id)!))), "corpses of older saves look like their namesakes");
            game.Loot.Restore([], game.Loot.Rules);
            foreach (var npc in npcs) { game.Content.Vanish(npc); game.Actors.RemoveActor(npc.Id); }
            await Frames(3);
        }
        camera?.QueueFree();
        return ok;
    }
}
