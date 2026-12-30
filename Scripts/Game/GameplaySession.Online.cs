using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.Net;
using CampCheck.Player;
using CampCheck.UI;
using CampCheck.World;
using Godot;

namespace CampCheck;

// Other people in the same zone. The server says who they are and where; this draws them and tells it about the player.
// docs/reference/online.md.
public partial class GameplaySession
{
    /// <summary>Movement is shown this much late, so that there is always a next position to walk towards.</summary>
    private const double PeerDelay = .2;
    private const double SendSeconds = .1;
    private const float PeerJumpMeters = 15f;
    internal const string PeerPrefix = "player_";

    private sealed class Peer(PlayerLook look, SpawnedNpc actor)
    {
        internal PlayerLook Look = look;
        internal SpawnedNpc Actor = actor;
        /// <summary>Stands for them in fights with the server's creatures.</summary>
        internal CampCheck.Game.Combat.CombatEngine? Engine;
        /// <summary>The corpse that is shown in place of their body while they are dead.</summary>
        internal string? Corpse;
        internal bool WasDead;
        internal readonly List<PlayerMove> Path = [];
        /// <summary>This computer's clock minus theirs, by the quickest message so far.</summary>
        internal double Ahead = double.MaxValue;
        internal uint Newest => Path.Count > 0 ? Path[^1].Time : 0;
    }

    private readonly Dictionary<ushort, Peer> _peers = new();
    private double _sendIn, _sinceMove;
    private PlayerMove _sent;
    private PlayerLook? _sentLook;

    /// <summary>The server the player is on, or null in single player.</summary>
    internal OnlineClient? Online { get; private set; }
    internal IEnumerable<SpawnedNpc> OtherPlayers => _peers.Values.Select(p => p.Actor);

    /// <summary>Listens to the server from here on. The app then tells the server that the player is here.</summary>
    /// <summary>On a server nobody has the debug tools without the host's word, also not a character who saved with them.</summary>
    private void HeedHost()
    {
        HeedStaff();
        if (Online is not { MayDebug: false }) return;
        if (Escape.DebugEnabled) Escape.SetDebugEnabled(false);
        // What the player gave themselves with the tools stays theirs.
        Character.DebugUnkillable = false;
        _world.Player?.SetDebugMovement(false, false);
    }

    internal void GoOnline(OnlineClient net)
    {
        Online = net;
        HeedHost();
        ShareLedger(net);
        net.DebugChanged += HeedHost;
        net.Appeared += ShowPeer;
        net.Gone += RemovePeer;
        net.PetSeen += ShowPet;
        net.PetsMoved += MoveFarPets;
        net.Moved += MovePeer;
        net.Gestured += PeerGesture;
        net.Reached += ShowPeerReach;
        Combat.AreaStruck += TellOwnReach;
        net.Landed += ShowLanding;
        Combat.VisualEffect += TellOwnLanding;
        Combat.AllyReached += TellOwnHelp;
        net.Heard += Hear;
        net.Listed += ListPlayers;
        net.SaveRefused += WarnUnsaved;
        net.Shared += HearZone;
        Combat.Far = new FarFights(this, 0);
        ShareParties(net);
        ShareTrades(net);
        ShareStalls(net);
        ShareShops(net);
        ShareGraves(net);
        ShareGuilds(net);
        ShareDuels(net);
        ShareBots(net);
        ShareSocial(net);
        ShareStaff(net);
        ShareKilling(net);
        ShareRooms(net);
        net.Copied += HearCopy;
        net.PutBack += GoBack;
        if (_world.Player != null)
        {
            _world.Player.Gestured += SendGesture;
            _world.Player.Jumped += net.Jump;
        }
        TreeExiting += GoOffline;
    }

    /// <summary>
    /// Whatever listens to the server stops here. The windows of a zone that was left are freed a few at a time, and one
    /// that is gone must not get in the way of the next zone's.
    /// </summary>
    private event Action? WentOffline;

    internal void GoOffline()
    {
        LeaveHall();
        if (Online is not { } net) return;
        Online = null;
        WentOffline?.Invoke();
        WentOffline = null;
        net.DebugChanged -= HeedHost;
        net.Appeared -= ShowPeer;
        net.Gone -= RemovePeer;
        net.PetSeen -= ShowPet;
        net.PetsMoved -= MoveFarPets;
        net.Moved -= MovePeer;
        net.Gestured -= PeerGesture;
        net.Reached -= ShowPeerReach;
        Combat.AreaStruck -= TellOwnReach;
        net.Landed -= ShowLanding;
        Combat.VisualEffect -= TellOwnLanding;
        Combat.AllyReached -= TellOwnHelp;
        net.Heard -= Hear;
        net.Listed -= ListPlayers;
        net.SaveRefused -= WarnUnsaved;
        net.Shared -= HearZone;
        net.Copied -= HearCopy;
        Combat.Far = null;
        net.PutBack -= GoBack;
        if (_world.Player != null && IsInstanceValid(_world.Player))
        {
            _world.Player.Gestured -= SendGesture;
            _world.Player.Jumped -= net.Jump;
        }
    }

    /// <summary>The server says where the player stands, because it does not believe how they got where they are.</summary>
    private void GoBack(Vector3 at)
    {
        if (!Character.IsAlive) return;
        MovePlayer(at);
        ShowMessage("The server has put you back.");
    }

    private static uint Clock => (uint)Time.GetTicksMsec();
    private void SendGesture(AvatarAnimState state) => Online?.Gesture((byte)state);
    private void WarnUnsaved(string why) => Say(ChatKind.System, "The server did not save your character. " + why);

    internal PlayerLook LookNow() => new(Character.Name, (byte)Character.Draft.Race, (byte)Character.Draft.Class, (byte)Character.Draft.Gender,
        (byte)Character.Draft.FaceIndex, (byte)Character.Level, WornGear.Of(Character).Items, Character.IllusionRace, Size: _spellSize, Mount: Character.Mount?.Spell ?? 0, Red: Character.FollowsDiscord, Marks: Persona.Marks, Surname: Persona.Surname, Deity: (byte)Character.Draft.Deity, Light: (byte)ItemLight.Of(Character), Prismatic: Character.IsPrismatic);

    /// <summary>Before anything where it matters to the server where the player stands. It arrives, and before what is sent next.</summary>
    private void TellPlace() => Online?.Move(_sent = MoveNow(), steady: true);

    internal PlayerMove MoveNow()
    {
        var player = _world.Player!;
        var at = player.GlobalPosition;
        var state = player.IsDead || player.IsLying ? AvatarAnimState.Death : player.IsClimbing ? AvatarAnimState.Climb : player.IsSitting ? AvatarAnimState.Sit : player.CurrentState == AvatarAnimState.SwimIdle || player.InOneShot && player.IsSwimming ? AvatarAnimState.Swim // Others see from the movement which of the two it is.
            : player.IsCrouching && (player.InOneShot || player.CurrentState == AvatarAnimState.CrouchWalk) ? AvatarAnimState.Crouch
            : player.InOneShot ? AvatarAnimState.Idle : player.CurrentState;
        var move = new PlayerMove(Clock, at.X, at.Y, at.Z, player.BodyYaw, (byte)state, (byte)Math.Clamp(100 * Character.Hp / Math.Max(1, Character.MaxHp), Character.IsAlive ? 1 : 0, 100), Spell: CastIdOf(Combat), Veiled: Character.IsInvisible || Combat.IsHidden, Hover: PlayerMove.HoverFrom(player.HoverMeters), Ghostly: Combat.IsGhostly);
        if (AboardNow is not { } deck) return move;
        return move with { Boat = NumberOf(Ferries!.Carrier!), DeckX = deck.X, DeckY = deck.Y, DeckZ = deck.Z, DeckYaw = deck.Yaw };
    }

    private void TickOnline(float dt)
    {
        if (Online is not { } net || _world.Player == null) return;
        foreach (var peer in _peers.Values)
        {
            Follow(peer);
            Veil(peer.Actor);
            Bury(peer);
            peer.Engine?.SetPlayerPosition(peer.Actor.WorldX, peer.Actor.WorldY, peer.Actor.WorldZ);
        }
        LayOut();
        TickFarParties(dt);
        TickTrade();
        TickStall(dt);
        TellShelved();
        TickDuel(dt);
        TickRivals(dt);
        TickFarPets();
        TickGraves();
        _sendIn -= dt;
        _sinceMove += dt;
        if (_sendIn > 0) return;
        _sendIn = SendSeconds;
        var now = MoveNow();
        // Someone who stands still is only heard from once a second.
        if (now with { Time = _sent.Time } != _sent || _sinceMove >= 1)
        {
            // A step may get lost, a leap may not: the server would look for the player in the wrong place.
            bool leap = new Vector3(now.X, now.Y, now.Z).DistanceTo(new Vector3(_sent.X, _sent.Y, _sent.Z)) > PeerJumpMeters;
            net.Move(_sent = now, steady: leap);
            _sinceMove = 0;
        }
        var look = LookNow();
        if (_sentLook != null && look != _sentLook) net.Look(look);
        _sentLook = look;
        TellPets(net);
        TellBots(net);
    }

    // ------------------------------------------------------------------------------------------------ the others

    private static string TitleOf(PlayerLook look) => look.Keeper == "" ? look.Guild : look.Keeper + "'s test player";

    private void ShowPeer(ushort id, PlayerLook look, PlayerMove move)
    {
        if (!Enum.IsDefined((RaceId)look.Race) || !Enum.IsDefined((GenderId)look.Gender) || !Enum.IsDefined((ClassId)look.Class)) return;
        _peers.TryGetValue(id, out var old);
        bool targeted = old != null && Target == old.Actor;
        if (old != null && look with { Level = old.Look.Level, Gear = old.Look.Gear, Guild = old.Look.Guild, Rank = old.Look.Rank, Mount = old.Look.Mount, Trades = old.Look.Trades, Red = old.Look.Red, Marks = old.Look.Marks, Surname = old.Look.Surname, Light = old.Look.Light, Deity = old.Look.Deity, Staff = old.Look.Staff, Prismatic = old.Look.Prismatic } == old.Look)
        {
            // The same body, only in other clothes.
            old.Look = look;
            old.Actor.Def.Level = look.Level;
            old.Actor.Gear = new(look.Gear, look.Face);
            old.Actor.Title = TitleOf(look);
            old.Actor.Mount = Mounts.Get(look.Mount);
            old.Actor.Trades = look.Trades;
            old.Actor.IsRed = look.Red;
            old.Actor.Light = look.Light;
            old.Actor.Staff = look.Staff;
            old.Actor.Prismatic = look.Prismatic;
            (old.Actor.Marks, old.Actor.Surname) = (look.Marks, look.Surname);
            Actors.Dress(old.Actor);
            if (targeted) UpdateTargetFrame();
            return;
        }
        var race = ClassicCharacterData.GetRace((RaceId)look.Race);
        var (model, size) = IllusionBody(look.Illusion, (GenderId)look.Gender) ?? (race.ModelCode((GenderId)look.Gender), ClassicHeights.GetHeightFeet((RaceId)look.Race));
        if (look.Size > 0f) size = look.Size;
        var actor = new SpawnedNpc
        {
            Def = new NpcDef { Id = PeerPrefix + id, Name = look.Name, Kind = NpcKind.Npc, ModelCode = model, HeightFeet = size, Level = look.Level, MaxHp = 100, Face = look.Illusion == 0 ? look.Face : 0,
                IsAttackable = IsHostile(id) },
            CurrentHp = move.Health, IsPlayer = true, Gear = new(look.Gear, look.Face), Title = TitleOf(look), Mount = Mounts.Get(look.Mount), Trades = look.Trades, IsRed = look.Red, Marks = look.Marks, Surname = look.Surname, Light = look.Light, Staff = look.Staff, Prismatic = look.Prismatic,
        };
        if (old != null)
        {
            Actors.RemoveTestPlayer(old.Actor.Id);
            (old.Look, old.Actor) = (look, actor);
        }
        else _peers[id] = old = new Peer(look, actor);
        Pose(actor, OnDeck(move));
        if (old.Path.Count == 0) AddMove(old, move);
        Actors.SpawnActor(actor);
        if (targeted) SelectTarget(actor);
    }

    private void RemovePeer(ushort id)
    {
        if (_foeId == id) EndDuel();
        DropPets(id);
        if (!_peers.Remove(id, out var peer)) return;
        if (Target == peer.Actor) SelectTarget(null);
        Actors.RemoveTestPlayer(peer.Actor.Id);
    }

    private void MovePeer(ushort id, PlayerMove move)
    {
        if (_peers.TryGetValue(id, out var peer)) AddMove(peer, move);
    }

    private static void AddMove(Peer peer, PlayerMove move)
    {
        if (peer.Path.Count > 0 && move.Time <= peer.Newest) return; // It was overtaken on the way.
        double ahead = Clock - (double)move.Time;
        // The clocks of two computers drift apart, so an old best is slowly given up.
        peer.Ahead = peer.Ahead == double.MaxValue ? ahead : Math.Min(ahead, peer.Ahead + .5);
        peer.Path.Add(move);
        if (peer.Path.Count > 30) peer.Path.RemoveAt(0);
    }

    /// <summary>Puts them where they were a moment ago, between the two positions around that time.</summary>
    private void Follow(Peer peer)
    {
        double then = Clock - peer.Ahead - PeerDelay * 1000;
        while (peer.Path.Count > 1 && peer.Path[1].Time <= then) peer.Path.RemoveAt(0);
        if (peer.Path.Count == 0) return;
        var past = peer.Path[0];
        if (peer.Path.Count == 1 || then <= past.Time) { Pose(peer.Actor, OnDeck(past)); BringAlong(peer.Actor, past.Boat); return; }
        var to = peer.Path[1];
        // Each of the two on the ship where it is now, so that a deck stays under their feet.
        byte boat = to.Boat == past.Boat ? to.Boat : (byte)0;
        (past, to) = (OnDeck(past), OnDeck(to));
        Vector3 a = new(past.X, past.Y, past.Z), b = new(to.X, to.Y, to.Z);
        // After standing still the last position is old. They set off about when the next one was sent.
        double start = Math.Max(past.Time, to.Time - SendSeconds * 2000);
        float part = a.DistanceTo(b) > PeerJumpMeters ? 0f : (float)Math.Clamp((then - start) / Math.Max(1, to.Time - start), 0, 1);
        var at = a.Lerp(b, part);
        Pose(peer.Actor, past with { X = at.X, Y = at.Y, Z = at.Z, Yaw = past.Yaw + TurnBetween(past, to) * part, Hover = (byte)Mathf.Lerp(past.Hover, to.Hover, part) });
        BringAlong(peer.Actor, boat);
    }

    /// <summary>
    /// How far they turned from one position to the next. The turn keys count on past a full circle, so a fast spin keeps
    /// its direction where messages were late or lost. More than anybody can turn in the time is a new heading, reached the short way.
    /// </summary>
    internal static float TurnBetween(PlayerMove past, PlayerMove to)
    {
        float turned = to.Yaw - past.Yaw, seconds = (to.Time - (float)past.Time) / 1000f;
        float most = seconds is > 0f and < .5f ? PlayerController.TurnRate(PlayerController.MinTurnRadius, true) * (seconds + .05f) : 0f;
        return MathF.Abs(turned) <= most ? turned : Mathf.AngleDifference(past.Yaw, to.Yaw);
    }

    /// <summary>Who does not see the invisible sees neither those behind a spell nor those who hide, not even in their own group.</summary>
    private void Veil(SpawnedNpc actor)
    {
        actor.Unseen = actor.Veiled && !Character.SeesInvisible;
        if (actor.Unseen && Target == actor && !IsGroupMate(actor)) SelectTarget(null);
    }

    /// <summary>The group window still reaches somebody whom the player cannot see, so that they can be healed.</summary>
    private bool IsGroupMate(SpawnedNpc actor) => PersonAt(actor) is { } person && Parties.Of(Character)?.Members.Contains(person) == true;

    private void Pose(SpawnedNpc actor, PlayerMove move)
    {
        actor.Veiled = move.Veiled;
        actor.Ghostly = move.Ghostly;
        actor.Hover = move.HoverMeters;
        Place(actor, new Vector3(move.X, move.Y, move.Z));
        actor.Yaw = move.Yaw;
        actor.CurrentHp = move.Health;
        actor.Casting = CastFrom(move.Spell);
        var state = (AvatarAnimState)move.State;
        actor.Swimming = state == AvatarAnimState.Swim;
        actor.Pose = state is AvatarAnimState.Sit or AvatarAnimState.Crouch or AvatarAnimState.Death or AvatarAnimState.Cast or AvatarAnimState.Jump or AvatarAnimState.Fall or AvatarAnimState.Climb
            or AvatarAnimState.InstrumentPercussion or AvatarAnimState.InstrumentStrings or AvatarAnimState.InstrumentBrass ? state : null;
    }

    /// <summary>Only a picture, so nobody waits for it when it gets lost.</summary>
    private void TellReach(ushort bot, AbilityDef ability, float meters, bool again)
        => TellFor(bot, Msg.Reach, w => { w.Write(ability.Id); w.Write(meters); w.Write(again); }, steady: false);
    private void TellOwnReach(AbilityDef ability, float meters, bool again) => TellReach(0, ability, meters, again);

    private void ShowPeerReach(ushort id, string spell, float meters, bool again)
    {
        if (_peers.TryGetValue(id, out var peer) && CastFrom(spell) is { } ability) Feedback.ShowReach(peer.Actor.Id, ability, At(peer.Actor), meters, again);
    }

    private void PeerGesture(ushort id, byte state)
    {
        if (Enum.IsDefined((AvatarAnimState)state) && _peers.TryGetValue(id, out var peer)) Actors.PlayOneShot(peer.Actor.Id, (AvatarAnimState)state);
    }

    // ------------------------------------------------------------------------------------------------ talk

    /// <param name="tongue">How it is said, such as ", in Elvish".</param>
    private static string Spoken(ChatKind kind, string name, string text, string tongue = "") => kind switch
    {
        ChatKind.Emote => $"{name} {text}",
        ChatKind.Shout => $"{name} shouts{tongue}, “{text}”",
        ChatKind.Ooc => $"{name} says out of character, “{text}”",
        ChatKind.Auction => $"{name} auctions{tongue}, “{text}”",
        ChatKind.General => $"{name} tells the zone{tongue}, “{text}”",
        ChatKind.Tell => $"{name} tells you{tongue}, “{text}”",
        ChatKind.Group => $"{name} tells the group{tongue}, “{text}”",
        ChatKind.Guild => $"{name} says to the guild{tongue}, “{text}”",
        ChatKind.Raid => $"{name} tells the raid{tongue}, “{text}”",
        _ => $"{name} says{tongue}, “{text}”",
    };

    /// <summary>Sends what the player said. False for channels that stay on this computer.</summary>
    private bool TalkOnline(ChatKind kind, string text)
    {
        if (kind == ChatKind.Tell)
        {
            string[] parts = text.Split(' ', 2);
            if (_bots.Any(b => Addressed(text, b.Actor.Name, out _) || Addressed(text, b.State.Name, out _)) || Content.Npcs.Any(n => n.IsAlive && Addressed(text, n.Name, out _))) return false;
            Online!.Say(kind, parts[0], parts[1], Spoken(kind));
            Say(kind, $"You tell {parts[0]}{InTongue(Spoken(kind).Language)}, “{parts[1]}”");
            return true;
        }
        if (kind is not (ChatKind.Say or ChatKind.Emote or ChatKind.Shout or ChatKind.Ooc or ChatKind.Auction or ChatKind.Group or ChatKind.Guild or ChatKind.Raid or ChatKind.General)) return false;
        if (kind == ChatKind.Guild && GuildName != "" && !GuildMay.HasFlag(GuildMay.Speak)) { Say(ChatKind.System, "Your rank may not talk in the guild."); return true; }
        bool pet = kind == ChatKind.Say && VoicePet != null;
        Online!.Say(kind, pet ? Wire.FromPet : "", text, Spoken(kind));
        Say(kind, Spoken(kind, pet ? SpeakerName : Character.Name, text, InTongue(Spoken(kind).Language)));
        return true;
    }

    /// <summary>Who comes and goes is news only about friends. That a connection broke, or is back, also matters to the group and raid.</summary>
    private bool Concerns(string text)
    {
        if (Comings.Read(text) is not { } news || Game.Social.SocialLists.Has(Social.Friends, news.Name)) return true;
        return news.Stays && (Parties.Own?.Members ?? []).Concat(Parties.InRaid(Character) ? Parties.Raiders : []).Any(m => m.Name.Equals(news.Name, StringComparison.OrdinalIgnoreCase));
    }

    private void Hear(ChatKind kind, string from, string text, Tongue tongue)
    {
        string heard = kind == ChatKind.System ? text : Languages.Heard(text, tongue.Skill, Character.Speaks(tongue.Language));
        bool ignored = kind != ChatKind.System && Social.Ignores(from);
        // Also what the player does not get to read, because a shared conversation has to be whole.
        if (kind == ChatKind.Tell) TellMemory.Keep(TellOwner, new(DateTime.UtcNow, from, false, text, ignored ? "from somebody you ignore" : heard != text ? "in a language you do not fully know" : ""));
        if (ignored || kind == ChatKind.System && !Concerns(text)) return;
        if (kind == ChatKind.Yell) { HearYell(from); return; }
        if (kind == ChatKind.Tell)
        {
            Online!.ToldBy = from;
            if (Settings.TellSound) _chime.Ring();
        }
        Say(kind, kind == ChatKind.System ? text : Spoken(kind, from, heard, InTongue(tongue.Language)));
        if (kind == ChatKind.Group) LearnByHearing(tongue);
        if (kind == ChatKind.Tell) AnswerWhileAway(from, text);
    }

    private void ListPlayers(IReadOnlyList<(PlayerLook Look, string Zone)> all)
    {
        if (_whoFor.TryDequeue(out var wanted) && wanted != null) { wanted(all); return; }
        Say(ChatKind.System, $"{all.Count} {(all.Count == 1 ? "player" : "players")} on {Online?.Server.Name}:");
        foreach (var (look, zone) in all.OrderBy(p => p.Look.Name))
            Say(ChatKind.System, WhoLine(look, zone));
    }
}
