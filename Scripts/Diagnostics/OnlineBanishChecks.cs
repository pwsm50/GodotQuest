using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Net;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Nagafen on a server, who sends away everyone above level 52. CAMP_CHECK_ONLINE_ONLY=banish runs only this, and needs a converted Nagafen's Lair with its map from EverQuest's places to the game's (soldungb_regions.json).</summary>
internal static class OnlineBanishChecks
{
    private const int Nagafen = 32040, Lavastorm = 27;

    internal static async Task Run(CampCheckApp app, OnlineClient friend, LoginForm form, Action<string> Tell, Action<bool, string> Check, Func<Func<bool>, string, double, Task> Until)
    {
        Tell("expansions 2");
        CreatureState? dragon = null;
        var weakSent = new List<int>();
        var strongSent = new List<int>();
        static Action<Msg, BinaryReader> Ear(List<int> sent, Action<CreatureState> seen) => (kind, r) =>
        {
            if (kind == Msg.Deed && (Deed)r.ReadByte() == Deed.Move) sent.Add(r.ReadInt32());
            if (kind != Msg.Creatures) return;
            r.ReadBoolean();
            for (int n = r.ReadUInt16(); n > 0; n--) seen(CreatureState.Read(r));
        };
        friend.Shared += Ear(weakSent, c => { if (c.Type == Nagafen && c.Alive) dragon = c; });
        var strong = await OnlineClient.LogInAsync(app, form);
        try
        {
            strong.Shared += Ear(strongSent, _ => { });
            static PlayerLook Look(string name, byte level) => new(name, (byte)RaceId.Human, (byte)ClassId.Warrior, (byte)GenderId.Male, 0, level);
            static PlayerMove At(Vector3 p) => new((uint)Time.GetTicksMsec(), p.X, p.Y, p.Z, 0, (byte)AvatarAnimState.Idle, 80);
            static void Arrive(OnlineClient who, int level) => who.Tell(Msg.QuestEnter, new QuestVisitor { Level = level, Hp = 100, MaxHp = 100 }.Write);
            var outside = new Vector3(5000, 0, 5000);
            friend.Leave();
            Check(await friend.EnterAsync(Guid.NewGuid().ToString("N"), "soldungb", Look("Weaker", 52), At(outside)) == null
                && await strong.EnterAsync(Guid.NewGuid().ToString("N"), "soldungb", Look("Stronger", 52), At(outside)) == null, "two of level 52 come into Nagafen's Lair");
            await Until(() => dragon != null, "Nagafen", 60);
            var lair = new Vector3(dragon!.X, dragon.Y, dragon.Z);
            Arrive(friend, 52);
            Arrive(strong, 52);
            friend.Move(At(lair + new Vector3(3, 0, 0)));
            strong.Move(At(lair + new Vector3(12, 0, 0)));
            await Wait(2);
            Check(weakSent.Count == 0 && strongSent.Count == 0, "Nagafen lets both stay");
            strong.Move(At(outside));
            await Wait(1);
            strong.Tell(Msg.Appeared, Look("Stronger", 53).Write);
            strong.Move(At(lair + new Vector3(12, 0, 0)));
            await Until(() => strongSent.Count > 0, "the banishment", 5);
            Check(strongSent[0] == Lavastorm && weakSent.Count == 0, "with level 53 he sends one to Lavastorm, though the other stands nearer");
            // Just outside the place he watches, where he can still see them.
            strong.Move(At(lair + new Vector3(240 * .3048f, 0, 0)));
            await Wait(1);
            strongSent.Clear();
            strong.Tell(Msg.Anger, w => { w.Write(dragon.Number); w.Write(50f); w.Write(false); });
            friend.Tell(Msg.Anger, w => { w.Write(dragon.Number); w.Write(5000f); w.Write(false); });
            await Until(() => strongSent.Count > 0, "the banishment from afar", 6);
            Check(strongSent[0] == Lavastorm && weakSent.Count == 0, "he also finds one who fights from afar, while he is after the other");
        }
        finally { strong.Close(); }

        async Task Wait(double seconds) => await app.ToSignal(app.GetTree().CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout);
    }
}
