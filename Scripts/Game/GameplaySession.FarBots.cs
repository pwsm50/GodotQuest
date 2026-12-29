using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Net;
using CampCheck.World;

namespace CampCheck;

// The player's own test players on a server. This game plays them, and the server knows each by an id like a player's, so
// that creatures and other people meet them as they would meet a player. docs/reference/online.md.
public partial class GameplaySession
{
    private (ushort Number, Action<IReadOnlyList<(ushort Id, string Name)>> Then)? _botsAsked;
    private ushort _botRequests;

    private TestPlayer? BotOf(ushort id) => id == 0 ? null : _bots.Find(b => b.Id == id);
    private TestPlayer? BotOf(CharacterState person) => _bots.Find(b => b.State == person);
    /// <summary>The id of a test player on the server, or 0 for the player.</summary>
    private ushort BotIdOf(CombatEngine? engine) => engine == null || engine == Combat ? (ushort)0 : _bots.Find(b => b.Engine == engine)?.Id ?? 0;

    private void ShareBots(OnlineClient net)
    {
        net.BotsGranted += HearGrant;
        WentOffline += () => net.BotsGranted -= HearGrant;
    }

    /// <param name="names">What they were called before. The server gives them those again if it can.</param>
    private void AskForBots(int count, Action<IReadOnlyList<(ushort Id, string Name)>> then, IReadOnlyList<string>? names = null)
    {
        if (_botsAsked != null) return;
        _botsAsked = (++_botRequests, then);
        Online?.Tell(Msg.BotAsk, w => { w.Write(_botRequests); w.Write((byte)count); w.Write((byte)(names?.Count ?? 0)); foreach (string name in names ?? []) w.Write(name); });
    }

    private void HearGrant(ushort number, IReadOnlyList<(ushort Id, string Name)> granted)
    {
        // They may have been sent away again before they came.
        if (_botsAsked is not { } asked || asked.Number != number || !IsInstanceValid(Chat)) return;
        _botsAsked = null;
        // When there is no room, the server says so itself.
        if (granted.Count > 0) asked.Then(granted);
    }

    /// <summary>Tells the server who the newest ones are.</summary>
    private void AnnounceBots(int count) => Online?.Tell(Msg.BotCome, w =>
    {
        w.Write((byte)count);
        foreach (var bot in _bots.TakeLast(count))
        {
            var draft = bot.State.Draft;
            w.Write(bot.Id);
            new PlayerLook(bot.State.Name, (byte)draft.Race, (byte)draft.Class, (byte)draft.Gender, (byte)draft.FaceIndex, (byte)bot.State.Level, bot.Actor.Gear!.Items, Light: (byte)bot.Actor.Light).Write(w);
            (bot.Sent = MoveOf(bot)).Write(w);
        }
    });

    /// <summary>What somebody does, as the server wants to hear it.</summary>
    /// <param name="bot">The test player who does it, or 0 for the player.</param>
    private void TellFor(ushort bot, Msg kind, Action<BinaryWriter> body, bool steady = true)
    {
        if (bot == 0) Online?.Tell(kind, body, steady);
        else Online?.Tell(Msg.BotAct, w => { w.Write(bot); w.Write((byte)kind); body(w); }, steady);
    }

    private PlayerMove MoveOf(TestPlayer bot)
    {
        var at = At(bot.Actor);
        var state = !bot.Up || bot.State.IsUnconscious ? AvatarAnimState.Death : bot.Actor.Swimming ? AvatarAnimState.Swim : bot.Engine.PlayerSitting ? AvatarAnimState.Sit : AvatarAnimState.Idle;
        return WithDeck(new PlayerMove(Clock, at.X, at.Y, at.Z, bot.Actor.Yaw, (byte)state, (byte)Math.Clamp(100 * bot.State.Hp / Math.Max(1, bot.State.MaxHp), bot.Up ? 1 : 0, 100), Spell: CastIdOf(bot.Engine), Veiled: bot.State.IsInvisible || bot.Engine.IsHidden, Hover: PlayerMove.HoverFrom(bot.Actor.Hover), Ghostly: bot.Engine.IsGhostly), bot.Actor);
    }

    /// <summary>Ten times a second, like the player's own steps.</summary>
    private void TellBots(OnlineClient net)
    {
        var moved = new List<TestPlayer>();
        foreach (var bot in _bots)
        {
            var now = MoveOf(bot);
            // Whoever stands still is only heard from once a second.
            if (now with { Time = bot.Sent.Time } != bot.Sent || now.Time - bot.Sent.Time >= 1000) { bot.Sent = now; moved.Add(bot); }
            bool standing = bot.Engine.CanFight;
            if (!HasCreatures || standing == bot.Standing) continue;
            bot.Standing = standing;
            TellFor(bot.Id, Msg.Standing, w => w.Write(standing));
        }
        if (moved.Count > 0) net.Mention(Msg.BotMoves, w =>
        {
            w.Write((byte)moved.Count);
            foreach (var bot in moved) { w.Write(bot.Id); bot.Sent.Write(w); }
        });
    }
}
