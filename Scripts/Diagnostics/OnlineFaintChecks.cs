using CampCheck.Game.Combat;
using CampCheck.Net;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Players who are knocked out in front of others. CAMP_CHECK_ONLINE_ONLY=fainting runs only this.</summary>
internal static class OnlineFaintChecks
{
    internal static async Task Run(CampCheckApp app, OnlineClient friend, Action<Vector3, AvatarAnimState, byte> walk, List<PlayerMove> seen, Action<bool, string> Check, Func<Func<bool>, string, double, Task> Until)
    {
        var game = app.World!.Gameplay!;
        var player = app.World.Player!;
        ushort me = app.Online!.Id;
        var heal = AbilityDatabase.Get("cleric_minor_healing")!;
        game.Character.TakeDamage(game.Character.Hp + 6);
        await Until(() => player.IsLying, "the player to fall", 5);
        await Until(() => seen.LastOrDefault() is { State: (byte)AvatarAnimState.Death, Health: 1 }, "the friend to see it", 5);
        Check(game.Character.IsUnconscious && game.Graves.All.Count == 0, "the player lies unconscious, and the friend sees them on the ground with a last bit of health");
        friend.Tell(Msg.Aid, w => { w.Write(me); w.Write((byte)AidKind.Heal); w.Write(heal.Id); w.Write(40); w.Write(false); });
        await Until(() => !game.Character.IsUnconscious, "the friend's heal", 5);
        await Until(() => !player.IsLying && seen.LastOrDefault().State != (byte)AvatarAnimState.Death, "the player to get up", 5);
        Check(game.Character.Hp is > 0 and < 45, $"the friend's heal brings them back, with {game.Character.Hp} health");

        // The other way round.
        walk(player.GlobalPosition + new Vector3(2, 0, 0), AvatarAnimState.Death, 1);
        await Until(() => game.OtherPlayers.Single().CurrentHp == 1, "the friend's fall", 5);
        game.SelectTarget(game.OtherPlayers.Single());
        Check(game.Combat.AllyTarget is { Player.IsAlive: true }, "a friend who lies unconscious can still be healed");
    }
}
