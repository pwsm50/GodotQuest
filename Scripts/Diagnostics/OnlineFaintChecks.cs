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

        // The friend dies. In every frame either their body or their corpse is seen, never both.
        var spot = player.GlobalPosition + new Vector3(2, 0, 0);
        async Task Dies(string how, bool lay)
        {
            string id = Guid.NewGuid().ToString("N"), name = game.OtherPlayers.Single().Name;
            int both = 0, none = 0, frames = 0;
            double? fall = null;
            void Look()
            {
                bool body = game.Actors.IsShownForTest(game.OtherPlayers.Single().Id) == true, corpse = game.Actors.CorpseOf(id)?.Visible == true;
                frames++;
                if (body && corpse) both++;
                if (!body && !corpse) none++;
                if (corpse) fall ??= game.Actors.FallOf(id);
            }
            game.GetTree().ProcessFrame += Look;
            void Graves(params Grave[] all) => friend.Tell(Msg.Graves, w => { w.Write((byte)all.Length); foreach (var g in all) g.Write(w); });
            Graves(new Grave(id, app.World!.Place, name, "hum", 6f, spot, 0f, true));
            walk(spot, AvatarAnimState.Death, 0);
            await Until(() => game.Actors.CorpseOf(id) != null, "the friend's corpse", 5);
            await game.ToSignal(game.GetTree().CreateTimer(2.5), SceneTreeTimer.SignalName.Timeout);
            bool gone = game.Actors.IsShownForTest(game.OtherPlayers.Single().Id) == false;
            walk(spot, AvatarAnimState.Idle, 50);
            await Until(() => game.OtherPlayers.Single().CurrentHp == 50, "the friend's return", 5);
            await game.ToSignal(game.GetTree().CreateTimer(.3), SceneTreeTimer.SignalName.Timeout);
            game.GetTree().ProcessFrame -= Look;
            bool back = game.Actors.IsShownForTest(game.OtherPlayers.Single().Id) == true && game.Actors.CorpseOf(id)?.Visible == true;
            // Raised beside the corpse, both are rightly there, for these last frames only.
            Check(gone && back && none == 0 && both < frames / 3 && (fall == null || (lay ? fall > .5 : fall < .5)), $"{how}: one body on the ground, and both once they are raised (gone {gone}, back {back}, {frames} frames, {both} with both, {none} with none, fall from {(fall > 1e6 ? "the end" : fall?.ToString("F2") ?? "no clip")})");
            Graves();
            await Until(() => game.Actors.CorpseOf(id) == null, "the corpse to go", 5);
        }
        await game.ToSignal(game.GetTree().CreateTimer(3), SceneTreeTimer.SignalName.Timeout);
        await Dies("the unconscious friend dies", true);
        walk(spot, AvatarAnimState.Idle, 100);
        await Until(() => game.OtherPlayers.Single().CurrentHp == 100, "the friend on their feet", 5);
        await Dies("the friend dies standing", false);

        // The player's own death after lying unconscious, as Paul saw it.
        game.Character.RestoreAll();
        await Until(() => !player.IsLying, "the player on their feet", 5);
        game.Character.TakeDamage(game.Character.Hp + 6);
        await Until(() => player.IsLying, "the player to fall", 5);
        await game.ToSignal(game.GetTree().CreateTimer(3), SceneTreeTimer.SignalName.Timeout);
        game.Character.TakeDamage(5000);
        await Until(() => game.Graves.All.Count == 1, "the player's corpse", 5);
        string mine = game.Graves.All[0].Id;
        Check(player.IsDead && !player.ModelRoot.Visible && game.Actors.CorpseOf(mine)?.Visible == true && game.Actors.FallOf(mine) is null or > .5, $"the unconscious player dies: the corpse lies there at once, without the body ({(game.Actors.FallOf(mine) is { } at ? at > 1e6 ? "the end" : at.ToString("F2") : "no clip")})");
        await Until(() => game.Character.IsAlive, "the player's return", 20);
        Check(player.ModelRoot.Visible, "and the body is back with life");
    }
}
