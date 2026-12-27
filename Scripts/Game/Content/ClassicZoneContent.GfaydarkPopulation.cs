using System;
using System.Collections.Generic;
using System.Text.Json;

namespace CampCheck.Game.Content;

public static partial class ClassicZoneContentDatabase
{
    private sealed record FaySpawn(int Id, string Name, string Model, string Kind, int Level,
        float Size, int Hp, int Min, int Max, float Delay, float Respawn, float[] Home,
        int Grid = 0, float[][]? Points = null);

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
                var family = row.Name.StartsWith("orc ") ? row.Name.Replace(' ','_') : families.GetValueOrDefault(row.Name);
                var credit = family == null ? null : "mob_gfay_"+family;
                bool primary = credit != null && (family == "orc_pawn" ? row.Id == 9289 : zone.FindNpc(credit) == null);
                npc = new NpcDef { Id = primary ? credit! : "gfay_spawn_"+row.Id, KillCreditId = credit,
                    Name = row.Name, Kind = Enum.Parse<NpcKind>(row.Kind), IsAttackable = row.Kind == "Mob" };
                zone.Npcs.Add(npc);
            }
            npc.ModelCode = row.Model;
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
            if (row.Points == null) continue;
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
                    FloorHint=p[2]*.3048f-.94f, WaitSeconds=p[4], LiftTransfer=lift });
            }
            zone.RoamPaths.Add(path);
            npc.RoamPathId = path.Id;
        }
    }
}
