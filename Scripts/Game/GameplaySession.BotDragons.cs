using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Items;
using Godot;

namespace CampCheck;

// How a raid of test players fights both dragons of the Arena: half of its groups at each, far apart, and nobody strikes the one that is
// already hurt more. docs/reference/dragon-flight.md.
public partial class GameplaySession
{
    /// <summary>How far from the middle each half holds its dragon, and from where they go to fight.</summary>
    private const float HoldMeters=48f,DragonPull=140f;
    /// <summary>How much more its dragon may be hurt before a half stops striking, in percent.</summary>
    private const float HoldBack=.6f;

    private int HalfOf(CharacterState member)
    {
        if(_fight?.Phase!=ArenaPhase.Fighting) return 0;
        var groups=Parties.Groups.Where(g=>g.Members.Count>0).ToList();
        int at=Parties.Of(member) is {} own ? groups.IndexOf(own) : -1;
        return at<0 || groups.Count<2 ? 0 : at*2/groups.Count;
    }

    private CombatMob? DragonAlive(int who)=>_combatMobs.GetValueOrDefault(ArenaFight.Both[who].Id) is {IsAlive:true} mob && Content.FindNpc(mob.DefId) is {IsAlive:true} ? mob : null;

    /// <summary>The dragon of this half, or the other one once its own has fallen.</summary>
    private CombatMob? Assigned(Band band)=>band.Dragon<0 ? null : DragonAlive(band.Dragon)??DragonAlive(1-band.Dragon);

    private Vector3 PostAt(int who,float meters)
    {
        var post=_ringMiddle+((SeatOf(ArenaFight.Both[who])-_ringMiddle) with {Y=0f}).Normalized()*meters;
        post.Y=_world.ClosestFloor(post.X,post.Z,_ringMiddle.Y,40f,_ringMiddle.Y);
        return post;
    }

    /// <summary>Where this half gets ready, behind its own dragon, once its players are near the platform. Null when they are not, or stay put.</summary>
    private Vector3? DragonPost(Band band)
    {
        if(Assigned(band)==null || _botsHold || band.WithPlayer && _world.Player is {} player && Planar(player.GlobalPosition,_ringMiddle)>DragonPull) return null;
        return PostAt(band.Dragon,HoldMeters+10f);
    }

    internal float PostFloor(int who,float meters)=>PostAt(who,meters).Y;

    private static int HealCost(CombatMob foe)=>foe.Profile.Spells.Entries.Where(e=>e.Use==MobSpellUse.Heal).Select(e=>e.Mana).DefaultIfEmpty().Min();

    /// <summary>Whoever can takes the mana of a boss that heals itself.</summary>
    private bool DrainsHealer(TestPlayer b,CombatMob foe)
    {
        if(foe.Raid==null || b.Class!=ClassId.Enchanter || LoreForTest==Lore.New) return false;
        if(HealCost(foe) is not (> 0 and var cost) || foe.Mana<cost/4) return false;
        if(b.Abilities.LastOrDefault(a=>a.TargetsEnemy && Affords(b,a) && a.Spell is {DurationFormula:0} spell && spell.Effects.Any(e=>e.Kind==15 && e.Base<=-10)
            && !spell.Effects.Any(e=>e.Kind==21) && !Blast(a) && a.TargetType!=AbilityTarget.PBAE) is {} drain && Use(b,drain,foe)) return true;
        // What it has left is for the next one.
        return foe.Mana>=cost && b.State.Mana<b.State.MaxMana*.8f;
    }

    /// <summary>Vox heals from half her health on. While somebody can still empty her mana first, she is not hurt that far.</summary>
    private const float DrainFirst=63f;

    /// <summary>What it will have left, in percent, when the poisons and fires already on it have burned for a while.</summary>
    private static float Soon(CombatMob foe,float seconds=18f)
        =>100f*(foe.Hp+foe.Effects.Where(e=>e.HpPerTick<0).Sum(e=>e.HpPerTick*(float)Math.Floor(Math.Min(seconds,e.RemainingSeconds)/6f)))/Math.Max(1,foe.MaxHp);

    /// <summary>Enchanters gather new mana for the next drain while nearly everybody still stands and is well.</summary>
    private static bool MayWait(Band band)
    {
        if(!band.Members.Any(b=>b.Up && b.Class==ClassId.Enchanter)) return false;
        if(band.Members.Any(b=>b.Up && b.Class==ClassId.Enchanter && b.State.Mana>=150)) return true;
        var up=band.Members.Where(b=>b.Up).ToList();
        return up.Count>=band.Members.Count*.8f && up.Average(b=>(float)b.State.Hp/Math.Max(1,b.State.MaxHp))>.6f;
    }

    private bool WaitsForOther(Band band,CombatMob foe)
    {
        if(LoreForTest==Lore.New) return false;
        if(Soon(foe,90f)<DrainFirst-3f && Percent(foe)>50f && HealCost(foe) is > 0 and var cost && foe.Mana>=cost && MayWait(band)) return true;
        int who=Array.FindIndex(ArenaFight.Both,d=>d.Id==foe.DefId);
        return who>=0 && DragonAlive(1-who) is {} other && (Percent(foe)<Percent(other)-HoldBack || Soon(foe)<Soon(other)-HoldBack);
    }

    /// <summary>The tank holds it outside, and everyone else stands at its flanks: not before its jaws and not behind its tail.</summary>
    private Vector3? StandAtDragon(TestPlayer b,CombatMob foe,bool held,Vector3 at)
    {
        int who=Array.FindIndex(ArenaFight.Both,d=>d.Id==foe.DefId);
        if(who<0 || LoreForTest==Lore.New) return null;
        var post=PostAt(who,HoldMeters);
        if(held && IsTank(b.Class)) return post;
        var dragon=new Vector3(foe.X,foe.Y,foe.Z);
        if(IsTank(b.Class) && b.Band.Tank==b) return null;
        bool fights=SummonGear.Fights(b.Class);
        float angle=foe.Yaw+(b.Place%2==0 ? 1f : -1f)*Mathf.DegToRad(114f+b.Place%3*5f);
        var spot=dragon+new Vector3(MathF.Sin(angle),0f,MathF.Cos(angle))*(fights ? CombatEngine.MeleeRange(foe)*.8f : 24f+b.Place%4);
        // Not for every step of the dragon.
        return at.DistanceTo(spot)<(fights ? 1.5f : 6f) ? at : spot;
    }
}
