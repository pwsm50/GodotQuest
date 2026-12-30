using CampCheck.Game.Content;
using CampCheck.Game.Items;
using MoonSharp.Interpreter;

namespace CampCheck.Game.Quests;

// What scripts can ask of creatures, the player, spawn points, doors and things on the ground. The names are the emulator's.

/// <summary>What creatures and the player have in common.</summary>
internal abstract class BodyThing(QuestEngine engine) : LuaThing(engine)
{
    protected abstract EqPlace Place { get; }

    /// <summary>EverQuest's heading towards a place, 0 to 256.</summary>
    internal static float HeadingTo(EqPlace from, float x, float y)
    {
        float turn = MathF.Atan2(x - from.X, y - from.Y) * 256f / MathF.Tau;
        return turn < 0 ? turn + 256f : turn;
    }

    /// <summary>Scripts ask whether a creature stands at the very place they sent it to. The way through the game's own scale costs the last digits.</summary>
    private static double Exact(float units) => Math.Round(units, 2);

    protected DynValue? Common(string command, LuaArgs a)
    {
        switch (command)
        {
            case "CastToMob" or "CastToNPC" or "CastToClient" or "CastToCorpse": return Engine.Wrap(this);
            case "GetX": return Of(Exact(Place.X));
            case "GetY": return Of(Exact(Place.Y));
            case "GetZ": return Of(Exact(Place.Z));
            case "GetHeading": return Of(Place.Heading);
            case "CalculateHeadingToTarget": return Of(HeadingTo(Place, a.Float(0), a.Float(1)));
            case "CalculateDistance":
            {
                var at = (a.Thing(0) as BodyThing)?.Place ?? new EqPlace(a.Float(0), a.Float(1), a.Float(2), 0);
                float x = at.X - Place.X, y = at.Y - Place.Y, z = at.Z - Place.Z;
                return Of(MathF.Sqrt(x * x + y * y + z * z));
            }
            case "CheckLoS" or "CheckLoSToLoc": return Of(true);
            case "CombatRange": return Of(a.Thing(0) is BodyThing b && MathF.Abs(b.Place.X - Place.X) + MathF.Abs(b.Place.Y - Place.Y) < 20);
            case "Charmed" or "IsMezzed" or "IsStunned" or "IsPet" or "IsCorpse" or "IsPlayerCorpse" or "IsRaidTarget" or "IsInvisible": return Of(false);
            // Sizes, looks, sounds and effects that show nothing here yet.
            case "SendSound" or "BuffFadeAll" or "BuffFadeByEffect" or "BuffFadeBySpellID" or "SendIllusionPacket" or "SendAppearancePacket" or "Stun" or "SetInvisible" or "SendWearChange": return Done;
            case "FindBuff" or "HasPet": return Of(false);
            case "GetPet" or "GetOwner" or "GetUltimateOwner": return Engine.Nobody;
        }
        return null;
    }
}

internal sealed class NpcThing(QuestEngine engine, Life life) : BodyThing(engine)
{
    internal Life Life => life;
    private SpawnedNpc Npc => life.Npc;
    /// <summary>Texture numbers from here on mean "leave it as it is".</summary>
    private const int Untouched = 100;
    protected override string Kind => "NPC";
    protected override EqPlace Place => Engine.Out(World.PlaceOf(Npc));
    // Scripts still ask a creature they have just sent away where it stood.
    public override bool Exists => !life.Gone;

    protected internal override DynValue? Do(string command, LuaArgs a)
    {
        bool acts = !Engine.Rehearses && !life.Gone;
        switch (command)
        {
            case "Say" or "Sayy": World.Speak(Npc, a.Text(0), Speech.Say); return Done;
            case "Shout": World.Speak(Npc, a.Text(0), Speech.Shout); return Done;
            case "Emote": World.Speak(Npc, a.Text(0), Speech.Emote); return Done;
            case "Message": return Done;
            case "CanTalk": return Of(true);

            case "GetID": return Of(life.Id);
            case "GetNPCTypeID" or "GetNPCType": return Of(life.Type);
            case "GetCleanName": return Of(Npc.Name);
            case "GetName": return Of(Npc.Name.Replace(' ', '_'));
            case "IsNPC" or "IsMob": return Of(true);
            case "IsClient" or "GetGM": return Of(false);
            case "Connected": return Of(false);
            case "GetLevel": return Of(Npc.Def.Level);
            case "GetRace": return Of(Npc.Def.Kin.Race);
            case "GetGender": return Of(Npc.Def.Kin.Gender);
            case "GetTexture": return Of(World.TextureOf(Npc));
            case "GetSize": return Of(Npc.Def.HeightFeet);
            case "GetAppearance": return Of(Npc.Rest);
            case "GetClass" or "GetDeity" or "GetBodyType": return Of(0);
            case "GetNPCFactionID": return Of(Npc.Def.FactionGroup);
            case "GetPrimaryFaction": return Of(FactionTable.Primary(Npc.Def.FactionGroup));
            case "GetGroup" or "GetRaid": return Engine.Nobody;

            case "GetHP": return Of(World.Hp(Npc));
            case "GetMaxHP": return Of(World.MaxHp(Npc));
            case "GetHPRatio": return Of(World.MaxHp(Npc) > 0 ? 100.0 * World.Hp(Npc) / World.MaxHp(Npc) : 100);
            case "GetManaRatio": return Of(100);
            case "SetHP": if (acts) World.SetHp(Npc, a.Int(0)); return Done;
            case "Heal": if (acts) World.SetHp(Npc, World.MaxHp(Npc)); return Done;
            case "HealDamage": if (acts) World.SetHp(Npc, World.Hp(Npc) + a.Int(0)); return Done;
            case "Damage": if (acts) World.SetHp(Npc, Math.Max(1, World.Hp(Npc) - a.Int(1))); return Done;
            case "Kill": if (acts) Engine.Remove(Npc, true); return Done;

            case "Depop": Engine.Remove(Npc, a.Flag(0)); return Done;
            case "Signal": if (acts) { var what = a[0]; Engine.Later(() => Engine.Signal(Npc, what)); } return Done;

            case "IsEngaged": return Of(World.Fighting(Npc));
            case "AddToHateList" or "SetHate":
                if (acts && a.IsPlayer(0)) World.Attack(Npc);
                else if (acts && a.Creature(0) is { } foe) World.AttackCreature(Npc, foe.Npc);
                return Done;
            case "RemoveFromHateList" or "WipeHateList": if (acts) World.Calm(Npc); return Done;
            case "GetHateList" or "GetHateListClients":
                return Engine.ListOf(World.FoeOf(Npc) is { } rival ? [Engine.Wrap(new HateThing(Engine, Engine.Wrap(rival)))]
                    : World.AngryAt(Npc).Select(foe => Engine.Wrap(new HateThing(Engine, foe == 0 ? Engine.Player : Engine.Wrap(new ClientThing(Engine, foe))))));
            case "GetHateTop" or "GetHateRandom" or "GetHateRandomClient" or "GetTarget" or "GetHateMost" or "GetHateClosest": return World.FoeOf(Npc) is { } enemy ? Engine.Wrap(enemy) : World.Fighting(Npc) ? Engine.Player : Engine.Nobody;
            case "GetHateAmount": return Of(World.Fighting(Npc) && World.FoeOf(Npc) == null && a.IsPlayer(0) ? 1 : 0);
            case "SetTarget" or "SetAssistRange" or "SetAggroRange" or "SetNPCAggro" or "SetCastRateDetrimental" or "AddAISpell" or "SetEndurance" or "SetSkill": return Done;
            case "SetBodyType": if (acts) SetSafe(a.Int(0) is 11 or 60 or 65 or 66 or 67); return Done;
            case "SetSpecialAbility":
                // 24 attacks no one, 25 cannot be fought, 35 takes no harm from players.
                // Whoever may be noticed again can still be out of reach, such as Coirnav while his minions live.
                if (acts && (a.Int(0) == 35 || a.Int(0) == 25 && a.Int(1) != 0)) SetSafe(a.Int(1) != 0);
                return Done;
            case "GetSpecialAbility": return Of(a.Int(0) is 25 or 35 && life.Safe ? 1 : 0);
            case "ModifyNPCStat":
                if (a.Text(0).Equals("ac", StringComparison.OrdinalIgnoreCase)) life.Armor = a.Int(1);
                if (acts) World.SetStat(Npc, a.Text(0), a.Text(1));
                return Done;
            case "SetBaseHP": if (acts) World.SetStat(Npc, "max_hp", a.Text(0)); return Done;
            case "SetMinDamage": if (acts) World.SetStat(Npc, "min_hit", a.Text(0)); return Done;
            case "SetMaxDamage": if (acts) World.SetStat(Npc, "max_hit", a.Text(0)); return Done;
            case "SetMR" or "SetFR" or "SetCR" or "SetDR" or "SetPR": if (acts) World.SetStat(Npc, command[3..], a.Text(0)); return Done;
            case "GetAC": return Of(life.Armor > 0 ? life.Armor : 8 + Npc.Def.Level * 8);
            case "SetNPCFactionID": if (acts) World.ChangeSides(Npc, a.Int(0)); return Done;

            case "CastSpell" or "SpellFinished":
            {
                if (!acts) return Of(true);
                bool byId = command == "CastSpell";
                if (byId ? a.Int(1) == ClientThing.PlayerId : a.IsPlayer(1)) World.Cast(Npc, a.Int(0), null);
                else World.Cast(Npc, a.Int(0), (byId ? Engine.LifeById(a.Int(1)) : a.Creature(1))?.Npc ?? Npc);
                return Of(true);
            }

            case "MoveTo": if (acts) World.MoveTo(Npc, Engine.In(new EqPlace(a.Float(0), a.Float(1), a.Float(2), a.Float(3))), !a.Missing(3) && a.Float(3) >= 0, a.Flag(4)); return Done;
            case "GMMove": if (acts) World.Put(Npc, Engine.In(new EqPlace(a.Float(0), a.Float(1), a.Float(2), a.Missing(3) ? Place.Heading : a.Float(3)))); return Done;
            case "SetHeading": if (acts) World.Put(Npc, World.PlaceOf(Npc) with { Heading = a.Float(0) }); return Done;
            case "SaveGuardSpot" or "SetGuardSpot":
                if (acts) World.SetHome(Npc, a.Count >= 3 ? Engine.In(new EqPlace(a.Float(0), a.Float(1), a.Float(2), a.Float(3))) : World.PlaceOf(Npc));
                return Done;
            case "FaceTarget": if (acts) World.Face(Npc, a.Creature(0) is { } other ? World.PlaceOf(other.Npc) : World.PlayerPlace); return Done;
            case "SetRunning": if (acts) Npc.Runs = a.Flag(0, true); return Done;
            case "SetRunspeed" or "SetWalkspeed" or "SetCurrentWP": return Done;
            case "SetWanderType": life.Wander = (WanderKind)a.Int(0); return Done;
            case "SetPauseType": life.Pause = (PauseKind)a.Int(0); return Done;
            case "IsMoving": return Of(Npc.Errand != null || Npc.Route != null && !Npc.Halted && Npc.WaitTimer <= 0);
            case "AssignWaypoints": if (acts) World.Walk(Npc, Engine.Number(a.Int(0))); return Done;
            case "StopWandering": if (acts) World.Walk(Npc, 0); return Done;
            case "PauseWandering": if (acts) { Npc.Halted = a.Number(0) < 1; Npc.WaitTimer = a.Float(0); } return Done;
            case "ResumeWandering": if (acts) { Npc.Halted = false; Npc.WaitTimer = 0; } return Done;
            case "RemoveWaypoints": if (acts) { World.Walk(Npc, 0); Npc.Route = null; } return Done;
            case "CalculateNewWaypoint" or "SetWaypointPause" or "AI_SetRoambox": return Done;
            case "AddWaypoint":
            {
                if (!acts) return Done;
                if (Npc.Route?.Id != QuestEngine.OwnRoute)
                {
                    // The emulator sets off for the second stop, so scripts put the creature's own place first.
                    (Npc.Route, Npc.PathIndex, Npc.PathDirection) = (new RoamPathDef { Id = QuestEngine.OwnRoute, Wander = life.Wander, Pause = life.Pause }, 1, 1);
                    (Npc.Errand, Npc.Halted, Npc.WaitTimer) = (null, false, 0f);
                }
                Npc.Route!.Points.Add(World.StopAt(Npc, Engine.In(new EqPlace(a.Float(0), a.Float(1), a.Float(2), a.Float(3))), a.Float(4)));
                return Done;
            }
            case "UpdateWaypoint": if (acts && Npc.Route is { } route) { Npc.PathIndex = Math.Clamp(a.Int(0), 0, Math.Max(0, route.Points.Count - 1)); Npc.WaitTimer = 0; } return Done;
            case "GetWaypointID": return Of(Npc.PathIndex);
            case "GetWaypointMax" or "GetMaxWp": return Of(Math.Max(0, (Npc.Route?.Points.Count ?? 0) - 1));
            case "GetWaypointPause": return Of(Npc.WaitTimer);
            case "GetGrid": return Of(QuestEngine.Grid(Npc));
            case "GetSpawnPointID": return Of(Npc.Def.SourcePoint ?? 0);
            case "GetSp2": return Of(Npc.Def.SourcePoint ?? 0);
            case "GetSpawnPointX" or "GetGuardPointX": return Of(Engine.Out(World.HomeOf(Npc)).X);
            case "GetSpawnPointY" or "GetGuardPointY": return Of(Engine.Out(World.HomeOf(Npc)).Y);
            case "GetSpawnPointZ" or "GetGuardPointZ": return Of(Engine.Out(World.HomeOf(Npc)).Z);
            case "GetSpawnPointH": return Of(Engine.Out(World.HomeOf(Npc)).Heading);

            case "DoAnim": if (acts) World.Play(Npc, a.Int(0)); return Done;
            case "SetAppearance": if (acts) World.Pose(Npc, a.Int(0)); return Done;
            case "ChangeSize": if (acts) World.Resize(Npc, a.Float(0)); return Done;
            // Another race forgets the gender it was given before, and a texture also counts for the head.
            case "SetRace": if (acts) World.TurnInto(Npc, a.Int(0) > 0 ? Npc.Def.Shape with { Race = a.Int(0), Gender = -1 } : CreatureShape.None); return Done;
            case "SetGender": if (acts) World.TurnInto(Npc, Npc.Def.Shape with { Gender = a.Int(0) }); return Done;
            case "SetTexture": if (acts && a.Int(0) < Untouched) World.TurnInto(Npc, Npc.Def.Shape with { Skin = a.Int(0), Head = a.Int(0) }); return Done;
            case "SendIllusionPacket":
            {
                if (!acts || a.Table(0) is not { } looks) return Done;
                int Look(string name, int most) => looks.Get(name) is { Type: DataType.Number } v && v.Number >= 0 && v.Number < most ? (int)v.Number : -1;
                int race = Look("race", short.MaxValue), skin = Look("texture", Untouched), head = Look("helmtexture", Untouched);
                World.TurnInto(Npc, new CreatureShape(race > 0 ? race : -1, Look("gender", 3), skin, head >= 0 ? head : skin));
                if (Look("size", 1000) is > 0 and var size) World.Resize(Npc, size);
                return Done;
            }

            // ---- what it carries
            case "AddItem": if (acts) World.AddLoot(Npc, a.Int(0)); return Done;
            case "RemoveItem" or "SetNoQuestPause" or "NukeItem" or "MerchantOpenShop" or "MerchantCloseShop": return Done;
            case "ClearItemList": if (acts) World.Strip(Npc); return Done;
            case "CountLoot" or "GetItemIDAt": return Of(0);
            case "AddQuestLoot": if (acts) Npc.Holding.Add(a.Int(0)); return Done;
            // Only "return_items" asks, after everything that is kept has left the table.
            case "GetQuestLoot": return Of(false);
            case "QuestLootCount": return Of(a.Int(0) == 0 ? 0 : Npc.Holding.Count(i => i == a.Int(0)));
            case "HasRequiredQuestLoot":
                return Of(Enumerable.Range(0, a.Count).Select(i => a.Int(i)).Where(i => i > 0).GroupBy(i => i).All(g => Npc.Holding.Count(k => k == g.Key) >= g.Count()));
            case "DeleteQuestLoot": if (acts) for (int i = 0; i < a.Count; i++) Npc.Holding.Remove(a.Int(i)); return Done;
            case "GetPetLoot": return Of(false);
            case "AddPetLoot": return Done;

            case "GetBoatID": return Of(0);
            case "SetTimer": return Done;
            case "SetEntityVariable": life.Notes[a.Text(0)] = a.Text(1); return Done;
            case "GetEntityVariable": return Of(life.Notes.GetValueOrDefault(a.Text(0), ""));
            case "EntityVariableExists": return Of(life.Notes.ContainsKey(a.Text(0)));
        }
        return Common(command, a);
    }

    private void SetSafe(bool safe)
    {
        life.Safe = safe;
        World.SetSafe(Npc, safe);
    }
}

/// <param name="who">One of the players on a server, or 0 for the one whom the script has to do with.</param>
internal sealed class ClientThing(QuestEngine engine, int who = 0) : BodyThing(engine)
{
    internal const int PlayerId = 1;
    private const int FirstBag = 22, Quintessence = 29165;
    protected override string Kind => "Client";
    protected override EqPlace Place => Engine.Out(World.PlayerPlace);

    /// <summary>Faction points to EverQuest's nine attitudes, from 1 for an ally to 9 for scowling.</summary>
    internal static int Attitude(int points) => points switch
    {
        >= 1100 => 1, >= 750 => 2, >= 500 => 3, >= 100 => 4, >= 0 => 5, >= -100 => 6, >= -500 => 7, >= -750 => 8, _ => 9,
    };

    protected internal override DynValue? Do(string command, LuaArgs a) => who == 0 ? Act(command, a) : World.As(who, () => Act(command, a));

    private DynValue? Act(string command, LuaArgs a)
    {
        bool acts = !Engine.Rehearses;
        switch (command)
        {
            case "GetID" or "AccountID": return Of(PlayerId);
            case "CharacterID": return Of(World.PlayerNumber);
            case "GetName" or "GetCleanName": return Of(World.PlayerName);
            case "IsClient" or "Connected": return Of(true);
            case "IsNPC" or "IsLD": return Of(false);
            case "GetLevel": return Of(World.Level);
            case "GetRace" or "GetBaseRace": return Of(World.Race);
            case "GetClass": return Of(World.Class);
            case "GetDeity": return Of(World.Deity);
            case "GetGender" or "GetBaseGender": return Of(World.Gender);
            case "IsWarriorClass": return Of(World.Class is 1 or 3 or 4 or 5 or 7 or 8 or 9);
            // The Plane of Time does not count game masters among the raid, only listens to them.
            case "GetGM": return Of(World.InDebugMode && (World.Zone != "potimeb" || Engine.Hears));
            case "Admin": return Of(World.InDebugMode ? 255 : 0);
            case "GetGuildName": return Of("");
            case "GetHP": return Of(World.PlayerHp);
            case "GetMaxHP": return Of(World.PlayerMaxHp);
            case "GetHPRatio": return Of(100.0 * World.PlayerHp / Math.Max(1, World.PlayerMaxHp));
            case "GetSkill" or "GetRawSkill": return Of(World.SkillOf(a.Int(0)));
            case "GetLanguageSkill": return Of(World.Speaks(a.Int(0)));
            case "SetSkill": return Done;
            case "SetPVP": if (acts) World.FollowDiscord(a.Flag(0)); return Done;
            // The Seer in the Plane of Knowledge would speak only to those who sit.
            case "IsSitting": return Of(true);
            case "GetFeigned" or "GetAppearance": return command == "GetAppearance" ? Of(0) : Of(false);
            case "IsEngaged": return Of(false);
            case "GetGroup": return World.InParty ? Engine.Wrap(new PartyThing(Engine)) : Engine.Nobody;
            // Everywhere else the scripts give the same to a raid as to the player.
            case "GetRaid": return World.Zone == "potimea" && World.Companions > 5 ? Engine.Wrap(new PartyThing(Engine)) : Engine.Nobody;
            case "GetTarget": return Engine.Nobody;

            case "Message": World.Tell(a.Text(1)); return Done;
            case "Say": World.Tell($"{World.PlayerName} says, '{a.Text(0)}'"); return Done;
            case "Emote" or "Shout": return Done;

            case "GetFactionValue": return Of(a.Creature(0) is { } of ? World.StandingWith(of.Npc) : 0);
            case "GetFactionLevel": return Of(a.Creature(5) is { } by ? Attitude(World.StandingWith(by.Npc)) : 5);
            case "SetFactionLevel2": World.ChangeStanding(a.Int(1), a.Int(2)); return Done;

            case "QuestReward": return Reward(a);
            case "SummonItem" or "SummonCursorItem":
            {
                // The last word marks a thing the script did not want.
                if (a.Flag(3)) World.Give(a.Int(0), 1);
                else Gift([a.Int(0)], Count(a.Int(0), a.Int(1)), 0, 0);
                return Done;
            }
            case "AddMoneyToPP":
                World.AddCopper(a.Int(0) + a.Int(1) * 10 + a.Int(2) * 100 + a.Int(3) * 1000);
                return Done;
            case "TakeMoneyFromPP": return Of(false);
            case "AddEXP": Gift([], 1, 0, a.Int(0)); return Done;
            case "AddEXPPercent": Engine.Gave(); World.AddExperiencePercent(a.Int(0), a.Int(1, 1)); return Done;

            case "HasItem": return Of(World.Has(a.Int(0)));
            case "GetItemIDAt": return Of(a.Int(0) switch
            {
                0 => Engine.InHand,
                // One script goes through the bags by itself, for the Quintessence of Elements.
                FirstBag => World.Has(Quintessence) ? Quintessence : 0,
                _ => 0,
            });
            case "FindOnCursor": return Of(false);
            case "NukeItem": return Of(acts && World.Take(a.Int(0)) ? 1 : 0);
            case "RemoveItem": if (acts) World.Take(a.Int(0)); return Done;

            case "SetZoneFlag": World.Memory.Zones.Add(a.Int(0)); return Done;
            case "ClearZoneFlag": World.Memory.Zones.Remove(a.Int(0)); return Done;
            case "HasZoneFlag": return Of(World.Memory.Zones.Contains(a.Int(0)));
            case "KeyRingAdd": World.Memory.Keys.Add(a.Int(0)); return Done;
            case "KeyRingCheck": return Of(World.Memory.Keys.Contains(a.Int(0)));

            // Player headings run to 512.
            case "MovePC": if (acts) World.Move(a.Int(0), new EqPlace(a.Float(1), a.Float(2), a.Float(3), a.Float(4) / 2)); return Done;
            case "GMMove": if (acts) World.Move(Engine.ZoneId, new EqPlace(a.Float(0), a.Float(1), a.Float(2), a.Float(3))); return Done;
            case "SetBindPoint": if (acts) World.BindHere(a.Int(0), new EqPlace(a.Float(2), a.Float(3), a.Float(4), 0)); return Done;
            case "GetBindZoneID": return Of(0);

            case "CastSpell" or "SpellFinished" or "SelfCast": if (acts) World.CastOnPlayer(a.Int(0)); return Of(true);
            case "Damage": if (acts) World.HurtPlayer(a.Int(1)); return Done;
            case "SetHP": if (acts) World.SetPlayerHp(a.Int(0)); return Done;
            case "Heal": if (acts) World.SetPlayerHp(World.PlayerMaxHp); return Done;
            case "Kill": if (acts) World.HurtPlayer(World.PlayerHp); return Done;
            case "SetBoatID" or "SetBoatName" or "SendMarqueeMessage" or "DoAnim" or "SetAppearance" or "ResumeWandering" or "RefundAA" or "ResetAA" or "MoveToGraveyard": return Done;
            case "GetBoatID": return Of(0);
            case "GetBoatName": return Of("");
            case "GetCorpseCount" or "GetCorpseID" or "GetCorpseItemAt": return Of(0);
        }
        return Common(command, a);
    }

    private static int Count(int item, int charges)
        => charges > 1 && DroppedItems.FindId(item) is { } id && ItemDatabase.Get(id) is { StackLimit: > 1 } ? charges : 1;

    private void Gift(List<int> items, int count, int copper, int xp)
    {
        Engine.Gave();
        items = items.Where(i => i > 0).ToList();
        foreach (int item in items) World.Give(item, count);
        if (copper > 0) World.AddCopper(copper);
        if (xp > 0) World.AddExperience(xp);
        World.Rewarded(new QuestGift(items, copper, xp));
    }

    private DynValue Reward(LuaArgs a)
    {
        if (a.Table(1) is not { } r)
        {
            Gift([a.Int(5)], 1, a.Int(1) + a.Int(2) * 10 + a.Int(3) * 100 + a.Int(4) * 1000, a.Int(6));
            // With the last word given, the creature's own faction likes the player better.
            if (a.Flag(7) && a.Creature(0)?.Npc.Def is { } giver && FactionTable.Primary(giver.FactionGroup) is > 0 and var own) World.ChangeStanding(own, 1);
            return Done;
        }
        int N(string key) => (int)(r.Get(key).CastToNumber() ?? 0);
        var items = new List<int>();
        if (r.Get("items").Type == DataType.Table) items.AddRange(r.Get("items").Table.Values.Select(v => (int)(v.CastToNumber() ?? 0)));
        else if (N("itemid") > 0) items.Add(N("itemid"));
        Gift(items, 1, N("copper") + N("silver") * 10 + N("gold") * 100 + N("platinum") * 1000, N("exp"));
        if (N("factionid") > 0) World.ChangeStanding(N("factionid"), N("factionmod"));
        return Done;
    }
}

/// <summary>The player's group. Only the player counts for scripts, whoever else is along.</summary>
internal sealed class PartyThing(QuestEngine engine) : LuaThing(engine)
{
    protected override string Kind => "Group";
    protected internal override DynValue? Do(string command, LuaArgs a) => command switch
    {
        "GetMember" => a.Int(0) == 0 ? Engine.Player : Engine.Nobody,
        "GroupCount" or "RaidCount" => Of(1 + World.Companions),
        "GetID" => Of(1),
        "GetLeader" => Engine.Player,
        "Message" => Tell(a.Text(a.Count - 1)),
        "DepopNPC" => Done,
        _ => null,
    };

    private DynValue Tell(string text)
    {
        World.Tell(text);
        return Done;
    }
}

internal sealed class EveryoneThing(QuestEngine engine) : LuaThing(engine)
{
    protected override string Kind => "EntityList";

    protected internal override DynValue? Do(string command, LuaArgs a)
    {
        bool acts = !Engine.Rehearses;
        switch (command)
        {
            case "IsMobSpawnedByNpcTypeID": return Of(Engine.IsLeft(a.Int(0)));
            case "GetMobByNpcTypeID" or "GetNPCByNPCTypeID": return Engine.Wrap(Engine.OfType(a.Int(0)).FirstOrDefault());
            case "IsMobSpawnedByEntityID": return Of(a.Int(0) == ClientThing.PlayerId || Engine.LifeById(a.Int(0)) is { Npc.IsAlive: true });
            case "GetClientByCharID":
                foreach (int who in World.Players)
                    if (World.As(who, () => World.PlayerNumber) == a.Int(0)) return Engine.Wrap(new ClientThing(Engine, who));
                return Engine.Player;
            case "GetMob" or "GetMobID" or "GetNPCByID" or "GetClientByID" or "GetID":
                return a[0].Type == DataType.String && !double.TryParse(a.Text(0), out _) ? ByName(a.Text(0)) : Engine.ById(a.Int(0));
            case "GetClientByName": return Engine.Player;
            case "IsMobSpawnBySpawnID": return Of(World.AtPoint(a.Int(0)) is { IsAlive: true });
            case "GetSpawnByID": return Engine.Wrap(new PointThing(Engine, a.Int(0)));
            case "GetNPCList": return Engine.ListOf(World.Living.Select(n => Engine.Wrap(n)));
            case "GetMobList": return Engine.ListOf(World.Living.Select(n => Engine.Wrap(n)).Concat(Everyone()));
            case "GetClientList": return Engine.ListOf(Everyone());
            case "GetObjectList": return Engine.ListOf(World.Ground.Where(g => !g.Taken).Select(g => Engine.Wrap(new ObjectThing(Engine, g))));
            case "GetCorpseList" or "GetDoorsList" or "GetSpawnList": return Engine.ListOf([]);
            case "GetDoorsByDoorID" or "FindDoor" or "GetDoorsByID": return Engine.Wrap(new DoorThing(Engine, a.Int(0)));
            case "GetRandomClient": return Engine.Player;
            case "RemoveFromHateLists" or "RemoveFromTargets": if (acts && a.Creature(0) is { } calm) World.Calm(calm.Npc); return Done;
            case "Message": World.Tell(a.Text(2)); return Done;
            case "MessageClose": World.Tell(a.Text(4)); return Done;
            case "MessageGroup": World.Tell(a.Text(3)); return Done;
            case "SignalMobsByNPCID":
            {
                var what = a[1];
                if (acts) foreach (var npc in Engine.OfType(a.Int(0)).ToList()) Engine.Later(() => Engine.Signal(npc, what));
                return Done;
            }
            case "OpenDoorsNear" or "SignalAllClients" or "ClearClientPetitionQueue": return Done;
        }
        return null;
    }

    private IEnumerable<DynValue> Everyone()
        => World.Players is { Count: > 1 } several ? several.Select(who => Engine.Wrap(new ClientThing(Engine, who))) : [Engine.Player];

    private DynValue ByName(string name) => Engine.Wrap(World.Living.FirstOrDefault(n => n.Name.Replace(' ', '_').Equals(name, StringComparison.OrdinalIgnoreCase)));
}

/// <summary>A spawn point, by its number in the TAKP data. Points the game leaves out do nothing.</summary>
internal sealed class PointThing(QuestEngine engine, int point) : LuaThing(engine)
{
    protected override string Kind => "Spawn";

    protected internal override DynValue? Do(string command, LuaArgs a)
    {
        bool acts = !Engine.Rehearses;
        var npc = World.AtPoint(point);
        switch (command)
        {
            case "GetID": return Of(point);
            case "Enable": if (acts) World.SwitchPoint(point, true); return Done;
            case "Disable": if (acts) { World.SwitchPoint(point, false); if (a.Flag(0) && npc != null) Engine.Remove(npc, false); } return Done;
            case "Enabled": return Of(true);
            case "Repop": if (acts) { if (npc is { IsAlive: true }) Engine.Remove(npc, false); if (a.Number(0) > 0) World.SetPointTimer(point, a.Float(0) / 1000f); else World.FillPoint(point); } return Done;
            case "Reset" or "SetTimer": if (acts && !a.Missing(0)) World.SetPointTimer(point, a.Float(0) / 1000f); return Done;
            case "SetRespawnTimer": if (acts) World.SetPointTimer(point, a.Float(0)); return Done;
            case "Depop" or "ForceDespawn": if (acts && npc != null) Engine.Remove(npc, true); return Done;
            case "GetNPC": return Engine.Wrap(npc is { IsAlive: true } ? npc : null);
            case "NPCPointerValid": return Of(npc is { IsAlive: true });
            case "CurrentNPCID": return Of(npc is { IsAlive: true } ? World.TypeOf(npc) : 0);
            case "SpawnGroupID": return Of(npc?.Def.Point?.Group.Id ?? 0);
            case "GetX": return Of(npc == null ? 0 : Engine.Out(World.HomeOf(npc)).X);
            case "GetY": return Of(npc == null ? 0 : Engine.Out(World.HomeOf(npc)).Y);
            case "GetZ": return Of(npc == null ? 0 : Engine.Out(World.HomeOf(npc)).Z);
            case "GetHeading": return Of(npc == null ? 0 : Engine.Out(World.HomeOf(npc)).Heading);
            case "SetVariance" or "LoadGrid": return Done;
        }
        return null;
    }
}

internal sealed class DoorThing(QuestEngine engine, int door) : LuaThing(engine)
{
    protected override string Kind => "Door";
    protected internal override DynValue? Do(string command, LuaArgs a)
    {
        switch (command)
        {
            case "GetDoorID" or "GetID": return Of(door);
            case "ForceOpen" or "Open" or "HandleClick" or "NPCOpen" or "ForceClose" or "Close":
                if (!Engine.Rehearses) World.UseDoor(door, !command.Contains("Close", StringComparison.Ordinal));
                return Done;
            case "SetLockPick" or "SetKeyItem" or "SetOpenType" or "SetDisableTimer" or "SetInvertState": return Done;
        }
        return null;
    }
}

internal sealed class ObjectThing(QuestEngine engine, GroundThing thing) : LuaThing(engine)
{
    protected override string Kind => "Object";
    public override bool Exists => !thing.Taken;
    protected internal override DynValue? Do(string command, LuaArgs a)
    {
        switch (command)
        {
            case "GetItemID" or "GetID": return Of(thing.Item);
            case "GetX": return Of(Engine.Out(thing.At).X);
            case "GetY": return Of(Engine.Out(thing.At).Y);
            case "GetZ": return Of(thing.At.Z);
            case "DepopWithTimer" or "Depop": if (!Engine.Rehearses) World.Lift(thing); return Done;
        }
        return null;
    }
}
