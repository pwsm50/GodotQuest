using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.Net;
using CampCheck.Player;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// Whether a corpse looks like the creature that died: armor of people, colors of bears and all others, and heads. The same for
/// players and all they wear and hold.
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
        if (capture != null) GameClock.SkipTo(12.5);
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
        // First, while nothing else lies there.
        foreach (var (name, who) in Outfits()) await Players(name, who);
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
        await OwnDeath();
        camera?.QueueFree();
        return ok;

        static string Hands(Node body) => string.Join(" ", NearMobTemplate.FindAll<BoneAttachment3D>(body)
            .Where(a => a.GetChildCount() > 0 && a.GetChild(0).HasMeta("eq_code")).Select(a => $"{a.BoneName}:{a.GetChild(0).GetMeta("eq_code").AsString()}").Order());

        // Players as others see them, standing and as the corpse that the server tells of.
        async Task Players(string name, (RaceId Race, GenderId Gender, Dictionary<EquipSlot, ItemDef> Gear)[] who)
        {
            var standing = new List<SpawnedNpc>();
            var graves = new List<PlayerCorpse>();
            foreach (var (race, gender, gear) in who)
            {
                var at = spot + side * ((standing.Count - (who.Length - 1) / 2f) * 2.1f);
                at = ground(at) ?? at;
                var def = ClassicCharacterData.GetRace(race);
                var grave = new PlayerCorpse
                {
                    Owner = "Somebody", Zone = world.ZoneCode, Model = def.ModelCode(gender), Height = def.HeightFeet, Face = 2, X = at.X, Y = at.Y, Z = at.Z, Yaw = MathF.Atan2(-way.X, -way.Z),
                    Gear = gear.ToDictionary(g => g.Key, g => new InventoryItem { Id = g.Value.Id, Count = 1 }),
                };
                var npc = new SpawnedNpc
                {
                    Def = new NpcDef { Id = $"player_corpse_{made++}", Name = "Somebody", Kind = NpcKind.Npc, ModelCode = grave.Model, HeightFeet = grave.Height, MaxHp = 100, Face = 2 },
                    CurrentHp = 100, IsPlayer = true, Gear = WornGear.Of(grave), WorldX = at.X, WorldY = at.Y, WorldZ = at.Z, Yaw = grave.Yaw,
                };
                game.Actors.SpawnActor(npc);
                standing.Add(npc);
                graves.Add(grave);
            }
            await Frames(3);
            if (capture != null) await capture($"corpse-{name}-1-alive", .3);
            for (int i = 0; i < standing.Count; i++)
            {
                var alive = game.Actors.BodyOf(standing[i].Id)!;
                string look = Look(alive), hands = Hands(alive), armor = game.Actors.WornMeshes(standing[i].Id);
                game.Actors.RemoveTestPlayer(standing[i].Id);
                var c = graves[i];
                using var wire = new MemoryStream();
                new Grave(c.Id, c.Zone, c.Name, c.Model, c.Height, new(c.X, c.Y, c.Z), c.Yaw, true, WornGear.Of(c).Items, c.Face).Write(new BinaryWriter(wire));
                wire.Position = 0;
                var told = Grave.Read(new BinaryReader(wire)).Body;
                wire.SetLength(0);
                told.Write(new BinaryWriter(wire));
                wire.Position = 0;
                game.Actors.ShowBody(SharedBody.Read(new BinaryReader(wire)).What, true, "");
                var body = game.Actors.CorpseOf(c.Id)!;
                int held = c.Gear.Keys.Count(s => s is EquipSlot.MainHand or EquipSlot.OffHand);
                Check(Look(body) == look && Hands(body) == hands && hands.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length == held, $"another player's corpse, {c.Model}, shows all it wore: {armor}; {hands}");
                if (capture != null) continue;
                // One's own, and bare once everything is taken.
                game.Actors.RemoveCorpse(c.Id);
                game.Actors.ShowCorpse(c, true);
                Check(Look(game.Actors.CorpseOf(c.Id)!) == look && Hands(game.Actors.CorpseOf(c.Id)!) == hands, $"and so does one's own, {c.Model}");
                game.Actors.RemoveCorpse(c.Id);
                c.Gear.Clear();
                game.Actors.ShowCorpse(c, true);
                Check(Look(game.Actors.CorpseOf(c.Id)!) != look && Hands(game.Actors.CorpseOf(c.Id)!) == "", $"an emptied one is bare, {c.Model}");
            }
            if (capture != null) await capture($"corpse-{name}-3-dead", .5);
            foreach (var c in graves) game.Actors.RemoveCorpse(c.Id);
            await Frames(3);
        }

        // The whole way: the player dies, takes some of it back, and the corpse shows the rest.
        async Task OwnDeath()
        {
            var hero = game.Character;
            hero.SetEquipmentSet(GearTier.Starter);
            string worn = WornGear.Of(hero).Items;
            hero.DebugUnkillable = false;
            hero.TakeDamage(1_000_000);
            for (int i = 0; i < 600 && game.Graves.All.Count == 0; i++) await Frames(1);
            var grave = game.Graves.All.Single();
            Check(worn.Any(char.IsLetter) && WornGear.Of(grave).Items == worn && Hands(game.Actors.CorpseOf(grave.Id)!) != "", $"the player's corpse has on what they died in: {worn}");
            var read = System.Text.Json.JsonSerializer.Deserialize<PlayerCorpse>(System.Text.Json.JsonSerializer.Serialize(grave))!;
            Check(WornGear.Of(read) == WornGear.Of(grave), "also after loading");
            string before = Look(game.Actors.CorpseOf(grave.Id)!);
            // Only the weapon is taken, as when the bags are full.
            grave.Gear.Remove(EquipSlot.MainHand);
            game.Graves.Move(grave, grave.X, grave.Y, grave.Z);
            Check(Hands(game.Actors.CorpseOf(grave.Id)!) == "" && Look(game.Actors.CorpseOf(grave.Id)!) != before, "what is taken no longer shows");
        }
    }

    /// <summary>Races in leather, chain, plate, robes and Velious armor, with helmets, weapons and shields.</summary>
    private static IEnumerable<(string, (RaceId, GenderId, Dictionary<EquipSlot, ItemDef>)[])> Outfits()
    {
        static Dictionary<EquipSlot, ItemDef> Wear(int look, int robe, int weapon, bool shield)
        {
            var gear = new Dictionary<EquipSlot, ItemDef>();
            void Put(EquipSlot slot, ItemDef? item) { if (item != null) gear[slot] = item; }
            foreach (var slot in new[] { EquipSlot.Head, EquipSlot.Chest, EquipSlot.Arms, EquipSlot.Wrist1, EquipSlot.Hands, EquipSlot.Legs, EquipSlot.Feet })
                Put(slot, ItemDatabase.All.FirstOrDefault(i => i.HasSourcedLook && i.Slot == slot && i.ArmorVisual?.Look == (slot == EquipSlot.Chest && robe > 0 ? robe : look)));
            var arms = ItemDatabase.All.Where(i => i.HasSourcedLook && i.WeaponVisual?.EqModelCode is { Length: > 0 }).ToList();
            Put(EquipSlot.MainHand, arms.Where(i => i.Slot == EquipSlot.MainHand && i.Kind != ItemKind.Shield).DistinctBy(i => i.WeaponVisual!.EqModelCode).ElementAtOrDefault(weapon));
            if (shield) Put(EquipSlot.OffHand, arms.Where(i => i.Kind == ItemKind.Shield).DistinctBy(i => i.WeaponVisual!.EqModelCode).ElementAtOrDefault(weapon % 3));
            return gear;
        }
        yield return ("players", [(RaceId.Human, GenderId.Male, Wear(3, 0, 1, true)), (RaceId.Barbarian, GenderId.Female, Wear(2, 0, 2, true)), (RaceId.Dwarf, GenderId.Male, Wear(3, 0, 3, true)),
            (RaceId.Erudite, GenderId.Male, Wear(1, 12, 4, false)), (RaceId.HighElf, GenderId.Female, Wear(1, 14, 5, false)), (RaceId.WoodElf, GenderId.Male, Wear(1, 0, 6, true))]);
        yield return ("players2", [(RaceId.DarkElf, GenderId.Female, Wear(2, 0, 7, true)), (RaceId.Gnome, GenderId.Male, Wear(1, 16, 8, false)), (RaceId.Halfling, GenderId.Female, Wear(1, 0, 9, true)),
            (RaceId.Human, GenderId.Female, Wear(21, 0, 10, true)), (RaceId.Troll, GenderId.Male, Wear(2, 0, 11, true)), (RaceId.Ogre, GenderId.Male, Wear(3, 0, 12, true))]);
    }
}
