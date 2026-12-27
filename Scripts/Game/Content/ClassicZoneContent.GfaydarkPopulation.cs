using System;
using System.Collections.Generic;
using System.Text.Json;

namespace CampCheck.Game.Content;

public static partial class ClassicZoneContentDatabase
{
    private sealed record FaySpawn(int Id, string Name, string Model, string Kind, int Level,
        float Size, int Hp, int Min, int Max, float Delay, float Respawn, float[] Home,
        int Grid = 0, float[][]? Points = null, int LegacyType = 0, SpawnChoice[]? Choices = null, int Type = 0);

    private static void PopulateFaydark(ZoneContentDef zone)
    {
        using var stream = typeof(ClassicZoneContentDatabase).Assembly.GetManifestResourceStream("Gfaydark.population.json")!;
        var rows = JsonSerializer.Deserialize<List<FaySpawn>>(stream, new JsonSerializerOptions(JsonSerializerDefaults.Web))!;
        // P99 camp, then a local quest compatibility spawn on the Butcherblock approach.
        rows.Add(new(0,"orc arsonist","orc","Mob",5,6,80,2,12,30,360,[2271,1958,-.75f,0]));
        rows.Add(new(-1,"orc runner","orc","Mob",5,6,80,2,12,30,360,[2420,-1550,-6.2f,0]));
        var bindings = new Dictionary<int,string> {
            [9411]="druid_gm",[9412]="ranger_gm",[9415]="rogue_gm",[9416]="bard_gm",[9417]="warrior_gm",
            [9398]="bard_scrolls",[9401]="ranger_scrolls",[9404]="druid_scrolls",[9496]="rogue_scrolls",
            [9499]="warrior_scrolls",[9428]="merchant_kelethin_arms",[9391]="merchant_kelethin_provisions",
            [9432]="dill_fireshine",[9239]="expin",[9447]="guard_brookrock",[9366]="guard_orcflayer",[9419]="guard_highmoon"
        };
        var families = new Dictionary<string,string> {
            ["a giant wasp drone"]="wasp_drone",["a black wolf"]="black_wolf",["a widow hatchling"]="widow_hatchling",
            ["a pixie trickster"]="pixie_trickster",["a brownie scout"]="brownie_scout",["a decaying skeleton"]="decaying_skeleton",
            ["a fae drake hatchling"]="fae_drake_hatchling",["a willowisp"]="will_o_wisp",["a bandit"]="bandit"
        };
        string? Family(string name) => name.StartsWith("orc ") ? name.Replace(' ','_') : families.GetValueOrDefault(name);
        foreach (var row in rows)
        {
            NpcDef npc;
            if (bindings.TryGetValue(row.Id, out var slug))
            {
                npc = zone.FindNpc("npc_gfaydark_"+slug) ?? throw new InvalidOperationException(slug);
                if (!slug.EndsWith("_gm")) npc.Name = row.Name;
            }
            else
            {
                var family = Family(row.Name);
                var credit = family == null ? null : "mob_gfay_"+family;
                bool primary = credit != null && (family == "orc_pawn" ? row.Id == 9289 : zone.FindNpc(credit) == null);
                npc = new NpcDef { Id = primary ? credit! : "gfay_spawn_"+row.Id, KillCreditId = credit,
                    Name = row.Name, Kind = Enum.Parse<NpcKind>(row.Kind), IsAttackable = row.Kind == "Mob" };
                zone.Npcs.Add(npc);
            }
            npc.LegacyType = row.LegacyType;
            if (row.Id > 0) npc.SourcePoint = row.Id;
            if (row.Type > 0) npc.SourceType = row.Type;
            npc.Choices = row.Choices;
            if (row.Choices != null)
                foreach (var c in row.Choices)
                    c.Credit = Family(c.Name) is string familyId ? "mob_gfay_"+familyId : "gfay_type_"+c.Type;
            // The tavern pair share a spawn and can be fought without affecting other townsfolk.
            if (row.Id == 9152) npc.IsAttackable = true;
            npc.ModelCode = row.Model;
            if (npc.Kind == NpcKind.Mob) { npc.OnlyOrcsAttack = true; npc.AggroRangeMeters = 9f; }
            npc.Level = row.Level;
            npc.HeightFeet = row.Size;
            npc.MaxHp = row.Hp;
            npc.DamageMin = row.Min;
            npc.DamageMax = row.Max;
            npc.AttackDelaySeconds = row.Delay * .1f;
            npc.RespawnSeconds = row.Respawn;
            npc.HasEqCoords = true;
            npc.EqX = row.Home[0];
            npc.EqY = row.Home[1];
            npc.EqZ = row.Home[2];
            npc.SpawnYaw = row.Home[3] * MathF.Tau / 512 - MathF.PI / 2;
            npc.OffsetX = -npc.EqY * .3048f;
            npc.OffsetZ = npc.EqX * .3048f;
            npc.GroundHintY = npc.EqZ * .3048f - .94f;
            if (row.Points == null)
            {
                // Local patrols for reported gridless spawns. Never override an imported route.
                if (row.Id is 9381 or 9225 or 9530 or 9531 or 9533 or 9536)
                {
                    var loop=new RoamPathDef {Id="gfay_local_"+row.Id,SpeedMetersPerSecond=1.65f,LoopMode=RoamLoopMode.Loop};
                    float angle=row.Id*2.399963f;
                    foreach(var (x,z) in new[]{(4,2),(3,7),(-3,8),(-5,3),(0,0)})
                        loop.Points.Add(new PathPointDef {
                            OffsetX=npc.OffsetX+x*MathF.Cos(angle)-z*MathF.Sin(angle),
                            OffsetZ=npc.OffsetZ+x*MathF.Sin(angle)+z*MathF.Cos(angle),
                            WaitSeconds=x==0 ? 2 : 0, FloorHint=npc.GroundHintY
                        });
                    npc.RoamPathId=loop.Id;
                    zone.RoamPaths.Add(loop);
                }
                continue;
            }
            var path = new RoamPathDef { Id = "gfay_grid_"+row.Grid, SpeedMetersPerSecond = row.Kind=="Guard" ? 1.55f : 1.65f };
            // The export omits grid types. Don't invent a long closing leg for an open forest trail.
            var first = row.Points[0];
            var last = row.Points[^1];
            float dx = first[0]-last[0], dy = first[1]-last[1];
            if (row.Kind == "Mob" && dx*dx + dy*dy > 30*30)
                path.LoopMode = RoamLoopMode.PingPong;
            foreach (var p in row.Points)
            {
                bool lift = p.Length > 5 && p[5] == 1;
                if (lift) path.Points[^1].WaitSeconds += 5;
                path.Points.Add(new PathPointDef { EqWaypoint=p, OffsetX=-p[1]*.3048f, OffsetZ=p[0]*.3048f,
                    FloorHint=p[2]*.3048f-.94f, WaitSeconds=row.Model=="bat" ? Math.Min(3f,p[4]) : p[4], LiftTransfer=lift });
            }
            zone.RoamPaths.Add(path);
            if (row.Grid < 0 && row.Choices != null)
            {
                // Only the bat inherits this inferred loop at the shared wasp point.
                foreach (var choice in row.Choices)
                    if (choice.Model=="bat") choice.VariantRoute=path.Id;
            }
            else npc.RoamPathId = path.Id;
        }
    }
}
