using Godot;

namespace CampCheck.World;

/// <summary>
/// What surrounds each epic weapon. Lengths are in the weapon's own units, x along it. The places, the kinds of thing and most
/// colors follow the emitters in EverQuest's own models; docs/reference/epic-weapons.md lists both side by side.
/// </summary>
internal static class WeaponLooks
{
    internal enum Style { Veil, Strands, Orb, Ring, Smoke, Chase }
    internal enum Shape { Wisp, Note, Leaf, Drop, Stone, Skull }

    /// <param name="Solid">How much it hides what is behind it: little for light, all for smoke.</param>
    internal sealed record Aura(Style Style, Vector3 From, Vector3 To, float Radius, Color Core, Color Edge, float Density = 3f, float Solid = .3f, float Flow = 1f, float Twist = 2f);

    internal sealed record Motes(Shape Shape, int Count, float Life, Vector2 Size, Vector3[] Places, Color[] Hues)
    {
        internal bool Spots;
        internal float Spread = .1f, Cling, Sag, Swirl, Drift, Rise, Fall, Drag, Sway, Spin, Streak = 1f;
        internal Vector3 Push;
        // Wisps.
        internal float Solid = .2f, Heart = 1f, Torn = 1f;
        // Everything else.
        internal float Glow = .8f, Gloss = .5f, Clear;
    }

    internal sealed record Look(Aura[] Auras, Motes[] Motes, Color Light, Vector3 LightAt, float Strength = 1f);

    private static Vector3 X(float x, float y = 0f, float z = 0f) => new(x, y, z);
    private static Color C(float r, float g, float b) => new(r, g, b);

    /// <summary>By the model, because EverQuest's emitters belong to it. "earth" is for the ranger's second sword, which shares its model with the first.</summary>
    private static readonly Dictionary<string, Look> All = new(StringComparer.OrdinalIgnoreCase)
    {
        // Bard, Singing Short Sword. EverQuest: blue notes at five places along the blade.
        ["it148"] = new(
            [new(Style.Strands, X(.45f), X(2.6f), .24f, C(.45f, .75f, 1f), C(.62f, .34f, 1f), 5f, .4f, 2.2f, 1.1f),
             new(Style.Veil, X(.35f), X(2.75f), .2f, C(.55f, .75f, 1f), C(.16f, .2f, .75f), 1.6f, .4f, 1.2f)],
            [new(Shape.Note, 24, 4.2f, new(.22f, .34f), [X(.6f), X(2.4f)], [C(.16f, .42f, 1f), C(.58f, .3f, 1f)]) { Spread = .07f, Cling = .32f, Sag = .2f, Fall = 1.3f, Drag = .5f, Sway = .22f, Drift = .12f, Glow = .95f, Gloss = .9f },
             new(Shape.Wisp, 22, 1.7f, new(.025f, .06f), [X(.5f), X(2.5f)], [C(.35f, .65f, 1f), C(.7f, .45f, 1f)]) { Spread = .1f, Drift = .35f, Fall = .25f, Drag = .8f, Sway = .25f, Heart = 1.6f, Torn = 0f }],
            C(.5f, .65f, 1f), X(1.6f)),

        // Cleric, Water Sprinkler of Nem Ankh. EverQuest: blue sparkles at the ball on the chain.
        ["it156"] = new(
            [new(Style.Orb, X(-.6f, -.5f, .02f), X(.52f, -.5f, .02f), .56f, C(.6f, .9f, 1f), C(.2f, .55f, 1f), 1.6f, .4f, .8f, .25f)],
            [new(Shape.Drop, 20, 1.5f, new(.06f, .12f), [X(-.2f, -.55f), X(.12f, -.55f)], [C(.35f, .7f, 1f), C(.7f, .92f, 1f)]) { Spread = .3f, Cling = .25f, Sag = .12f, Fall = 3.2f, Drift = .3f, Streak = 1.25f, Glow = .75f, Gloss = 1.4f, Clear = .8f },
             new(Shape.Wisp, 14, 1.5f, new(.14f, .28f), [X(-.2f, -.5f), X(.12f, -.5f)], [C(.16f, .42f, .85f), C(.4f, .7f, .95f)]) { Spread = .25f, Fall = .35f, Drift = .15f, Sway = .15f, Heart = 0f, Solid = .3f }],
            C(.45f, .75f, 1f), X(-.04f, -.5f)),

        // Druid, Nature Walker's Scimitar. EverQuest: green leaves at five places along the blade.
        ["it150"] = new(
            [new(Style.Veil, X(.2f), X(2.55f), .3f, C(.75f, 1f, .4f), C(.08f, .55f, .16f), 1.9f, .4f, .8f)],
            [new(Shape.Leaf, 13, 3f, new(.13f, .24f), [X(.4f), X(2.2f)], [C(.14f, .62f, .2f), C(.55f, .78f, .16f)]) { Spread = .16f, Cling = .3f, Swirl = .25f, Fall = .4f, Drag = .7f, Drift = .4f, Sway = .55f, Spin = 2.6f, Glow = .45f, Gloss = .25f },
             new(Shape.Wisp, 16, 2.2f, new(.025f, .055f), [X(.3f), X(2.4f)], [C(.95f, .95f, .35f), C(.5f, 1f, .4f)]) { Spread = .2f, Rise = .25f, Sway = .35f, Heart = 1.6f, Torn = 0f }],
            C(.6f, 1f, .5f), X(1.4f)),

        // Enchanter, Staff of the Serpent. EverQuest: nothing. Two threads that coil up the snake, and a dazed haze at its head.
        ["it157"] = new(
            [new(Style.Strands, X(-.9f, 0, -.02f), X(1.65f, -.05f, -.02f), .2f, C(1f, .3f, .85f), C(.25f, .75f, 1f), 7f, .4f, 1.9f, 1.05f),
             new(Style.Smoke, X(1f, -.08f, 0), X(1.85f, -.08f, 0), .34f, C(1f, .55f, 1f), C(.36f, .07f, .46f), 2.2f, .35f, .5f)],
            [new(Shape.Wisp, 18, 2f, new(.03f, .07f), [X(-.2f), X(1.5f)], [C(1f, .35f, .85f), C(.45f, .6f, 1f)]) { Spread = .16f, Cling = .75f, Swirl = .7f, Push = X(.35f), Drift = .15f, Heart = 1.5f, Torn = 0f }],
            C(.95f, .5f, 1f), X(1.4f)),

        // Magician, Orb of Mastery. EverQuest: red, blue, brown and green stars at the four gems, and a purple whorl between them.
        ["it151"] = new(
            [new(Style.Orb, X(1.34f), X(1.86f), .26f, C(.95f, .6f, 1f), C(.6f, .2f, 1f), 3.4f, .4f, 1.2f, 1.6f)],
            [new(Shape.Wisp, 36, 1.3f, new(.07f, .13f), [X(1.08f, 0, -.24f), X(1.07f, 0, .24f), X(1.07f, -.24f, 0), X(1.08f, .24f, 0)], [C(1f, .2f, .05f), C(.1f, .35f, 1f), C(.75f, .42f, .12f), C(.15f, .95f, .2f)]) { Spots = true, Spread = .03f, Cling = .8f, Swirl = .8f, Push = X(.12f), Drift = .2f, Rise = .15f, Heart = 1f, Torn = .5f },
             new(Shape.Wisp, 14, 1.4f, new(.03f, .05f), [X(1.08f, 0, -.24f), X(1.07f, 0, .24f), X(1.07f, -.24f, 0), X(1.08f, .24f, 0)], [C(1f, .35f, .1f), C(.3f, .55f, 1f), C(.95f, .6f, .2f), C(.35f, 1f, .4f)]) { Spots = true, Spread = .06f, Drift = .4f, Rise = .35f, Drag = .7f, Sway = .3f, Heart = 1.7f, Torn = 0f }],
            C(.8f, .6f, 1f), X(1.3f)),

        // Monk, Celestial Fists, on each hand. EverQuest: a turning steel yin and yang. It faces along the model's Y, which is
        // forward out of the fist, so the two circle upright around the knuckles and not level around the wrist.
        ["it159"] = new(
            [new(Style.Chase, X(0, .47f), X(0, -.37f), .7f, C(1f, .8f, .42f), C(.2f, .16f, .62f), 4.5f, .4f, 3.4f)],
            [new(Shape.Wisp, 9, 1.1f, new(.03f, .06f), [X(0, .05f), X(.05f, .05f)], [C(1f, .85f, .5f), C(.8f, .9f, 1f)]) { Spread = .34f, Drift = .2f, Rise = .3f, Heart = 1.5f, Torn = 0f }],
            C(1f, .9f, .7f), X(0, .05f), .7f),

        // Necromancer, Scythe of the Shadowed Soul. EverQuest: pale stars at the head of the scythe.
        ["it153"] = new(
            [new(Style.Smoke, X(1.72f, .55f, .04f), X(1.98f, -2.05f, -.12f), .36f, C(.45f, 1f, .62f), C(.02f, .025f, .03f), 3.2f, .95f, .8f)],
            [new(Shape.Wisp, 15, 2.2f, new(.2f, .42f), [X(1.8f, .2f, .04f), X(1.95f, -1.7f, -.1f)], [C(.03f, .035f, .04f), C(.05f, .1f, .07f)]) { Spread = .12f, Fall = .12f, Drift = .12f, Drag = .6f, Sway = .16f, Heart = 0f, Solid = 1f },
             new(Shape.Wisp, 14, 2f, new(.035f, .075f), [X(1.8f, .2f, .04f), X(1.95f, -1.7f, -.1f)], [C(.5f, 1f, .66f), C(.8f, .95f, .9f)]) { Spread = .16f, Rise = .4f, Sway = .4f, Heart = 1.7f, Torn = .3f }],
            C(.5f, 1f, .66f), X(1.85f, -.6f), .8f),

        // Paladin, Fiery Defender. EverQuest: 24 fires along a blade that is not there. HeldFlame draws the body of the
        // fire; these are the tongues around it and the embers.
        ["it160"] = new([new(Style.Veil, X(.55f), X(4.9f), .4f, C(1f, .8f, .25f), C(1f, .2f, .02f), 2.4f, .7f, 4f)],
            [new(Shape.Wisp, 26, 1.5f, new(.025f, .06f), [X(.7f), X(4f)], [C(1f, .42f, .06f), C(1f, .78f, .3f)]) { Spread = .22f, Rise = 1f, Drift = .25f, Drag = .5f, Sway = .5f, Heart = 2f, Torn = 0f }],
            default, default, 0f),

        // Ranger, Swiftwind, blessed by the Storm Lord. EverQuest: nothing. Wind that winds around the blade, and sparks of the storm.
        ["it149"] = new(
            [new(Style.Strands, X(.35f), X(3f), .34f, C(.85f, .97f, 1f), C(.45f, .75f, .95f), 2.6f, .4f, 5.5f, .85f)],
            [new(Shape.Wisp, 12, .5f, new(.012f, .022f), [X(.5f), X(2.7f)], [C(.6f, .85f, 1f), C(.9f, .97f, 1f)]) { Spread = .1f, Drift = 1.6f, Streak = 6f, Drag = 2f, Heart = 2.4f, Torn = 0f },
             new(Shape.Wisp, 14, 1.4f, new(.09f, .18f), [X(.5f), X(2.7f)], [C(.5f, .68f, .8f), C(.75f, .88f, .95f)]) { Spread = .15f, Cling = .5f, Swirl = 1.1f, Push = X(.5f), Drift = .5f, Drag = .8f, Heart = 0f, Solid = .15f }],
            C(.7f, .88f, 1f), X(1.8f), .8f),

        // Ranger, Earthcaller, blessed by the Earth Goddess. EverQuest: nothing. Stones that hover around the blade and fall as dust.
        ["earth"] = new(
            [new(Style.Veil, X(.3f), X(2.95f), .26f, C(1f, .8f, .3f), C(.4f, .32f, .05f), 1.8f, .4f, .5f)],
            [new(Shape.Stone, 15, 2.8f, new(.05f, .12f), [X(.45f), X(2.6f)], [C(.46f, .34f, .2f), C(.36f, .42f, .2f)]) { Spread = .26f, Cling = .68f, Swirl = .28f, Fall = 3f, Spin = 1.8f, Glow = .25f, Gloss = .1f },
             new(Shape.Wisp, 14, 2f, new(.1f, .2f), [X(.45f), X(2.6f)], [C(.4f, .27f, .1f), C(.5f, .45f, .14f)]) { Spread = .14f, Fall = .3f, Drag = .5f, Sway = .15f, Heart = 0f, Solid = .4f },
             new(Shape.Wisp, 10, 1.9f, new(.025f, .05f), [X(.4f), X(2.7f)], [C(1f, .8f, .3f), C(.7f, 1f, .35f)]) { Spread = .16f, Rise = .3f, Sway = .3f, Heart = 1.6f, Torn = 0f }],
            C(1f, .82f, .45f), X(1.7f), .8f),

        // Rogue, Ragebringer. EverQuest: a ball of poison, green and orange, at the tip.
        ["it140"] = new(
            [new(Style.Veil, X(.35f), X(1.65f), .2f, C(.75f, 1f, .15f), C(.08f, .42f, .03f), 3f, .4f, .7f),
             new(Style.Orb, X(1.18f), X(1.54f), .18f, C(1f, .5f, .08f), C(.4f, 1f, .1f), 3.4f, .4f, 1.4f, 1.3f)],
            [new(Shape.Drop, 9, 1.7f, new(.06f, .1f), [X(.55f), X(1.4f)], [C(.3f, .85f, .05f), C(.6f, .95f, .1f)]) { Spread = .05f, Cling = .45f, Sag = .14f, Fall = 3.4f, Streak = 1.3f, Glow = .8f, Gloss = 1.2f, Clear = .35f },
             new(Shape.Wisp, 12, 1.8f, new(.09f, .18f), [X(.5f), X(1.4f)], [C(.1f, .4f, .03f), C(.35f, .55f, .05f)]) { Spread = .08f, Rise = .3f, Sway = .2f, Heart = 0f, Solid = .4f }],
            C(.6f, 1f, .3f), X(1.1f), .8f),

        // Shadow Knight, Innoruuk's Curse. EverQuest: red skulls that rise from the skull on the guard.
        ["it145"] = new(
            [new(Style.Smoke, X(.45f), X(4.4f), .42f, C(1f, .1f, .05f), C(.035f, .005f, .02f), 2.6f, .9f, .9f)],
            [new(Shape.Skull, 4, 2.8f, new(.24f, .38f), [X(.66f), X(2.6f)], [C(1f, .1f, .05f), C(.75f, .06f, .12f)]) { Spread = .2f, Rise = .42f, Drift = .2f, Sway = .2f },
             new(Shape.Wisp, 20, 1.8f, new(.03f, .065f), [X(.6f), X(4f)], [C(1f, .15f, .05f), C(.8f, .1f, .35f)]) { Spread = .22f, Rise = .5f, Sway = .4f, Heart = 1.6f, Torn = .3f }],
            C(1f, .35f, .28f), X(1.6f)),

        // Shaman, Spear of Fate. EverQuest: a blue corona around the feathers.
        ["it154"] = new(
            [new(Style.Ring, X(1.02f, 0, -.02f), X(1.36f, 0, -.02f), .72f, C(.55f, .95f, 1f), C(.06f, .2f, 1f), 7f, .4f, 1f)],
            [new(Shape.Wisp, 22, 1.5f, new(.04f, .09f), [X(1.1f), X(1.28f)], [C(.15f, .4f, 1f), C(.45f, .9f, 1f)]) { Spread = .5f, Cling = .6f, Swirl = .5f, Drift = .45f, Rise = .25f, Heart = 1.5f, Torn = .4f }],
            C(.4f, .7f, 1f), X(1.2f)),

        // Warrior, Blade of Tactics. EverQuest: blue stars that stream up the blade.
        ["it141"] = Stream(C(.35f, .6f, 1f), C(.1f, .08f, .75f), 3.2f),
        // Warrior, Blade of Strategy. EverQuest: the same in red.
        ["it142"] = Stream(C(1f, .42f, .22f), C(.75f, .02f, .02f), 3.2f),
        // Warrior, Jagged Blade of War. EverQuest: both streams side by side.
        ["it146"] = new(
            [new(Style.Strands, X(.55f), X(4.45f), .34f, C(.2f, .4f, 1f), C(1f, .1f, .05f), 6f, .4f, 3.6f, .8f)],
            [Sparks(C(.3f, .5f, 1f), C(.12f, .12f, .9f), 4.1f, .08f), Sparks(C(1f, .4f, .2f), C(.9f, .05f, .03f), 4.1f, -.08f)],
            C(.85f, .55f, .9f), X(2.2f)),

        // Wizard, Staff of the Four. EverQuest: blue lightning on a ball, a fire in it, and blue sparks down the staff.
        ["it155"] = new(
            [new(Style.Orb, X(1.2f, .02f), X(2.18f, .02f), .49f, C(1f, .5f, .1f), C(.3f, .65f, 1f), 3f, .4f, 1.3f, 3.2f)],
            [new(Shape.Wisp, 16, 1.1f, new(.03f, .06f), [X(1.5f), X(1.8f)], [C(.3f, .6f, 1f), C(.6f, .85f, 1f)]) { Spread = .38f, Fall = 1.4f, Drift = .2f, Heart = 1.8f, Torn = 0f },
             new(Shape.Wisp, 10, .4f, new(.014f, .024f), [X(1.6f), X(1.75f)], [C(.5f, .8f, 1f), C(.8f, .95f, 1f)]) { Spread = .4f, Drift = 2.2f, Streak = 6f, Drag = 2.5f, Heart = 2.4f, Torn = 0f }],
            C(.6f, .75f, 1f), X(1.7f), 1.1f),

        // Beastlord, Claws of the Savage Spirit. EverQuest: pale puffs that rise from the claw of the off hand.
        ["it10029"] = Spirit(-.27f),
        ["it10015"] = Spirit(0f),
    };

    private static Motes Sparks(Color one, Color two, float to, float side) => new(Shape.Wisp, 22, .95f, new(.03f, .06f), [X(.6f, side), X(to * .55f, side)], [one, two])
        { Spread = .06f, Cling = .7f, Push = X(to * .5f), Drift = .5f, Drag = .5f, Heart = 1.7f, Torn = .2f };

    private static Look Stream(Color core, Color edge, float to) => new(
        [new(Style.Veil, X(.4f), X(to + .25f), .24f, core, edge, 2.8f, .4f, 3.4f)],
        [Sparks(core, edge.Lerp(core, .35f), to, 0f)],
        edge.Lerp(core, .6f), X(to * .5f));

    /// <param name="lean">How far the tips of the claws stand out to the side.</param>
    private static Look Spirit(float lean) => new(
        [new(Style.Veil, X(0, -.1f, lean * .2f), X(0, -1.35f, lean * 1.6f), .32f, C(.8f, 1f, 1f), C(.12f, .5f, .7f), 2f, .4f, 1.4f)],
        [new(Shape.Wisp, 12, 1.5f, new(.12f, .24f), [X(0, -.2f, lean * .3f), X(0, -1f, lean * 1.4f)], [C(.3f, .62f, .75f), C(.6f, .85f, .9f)]) { Spread = .2f, Rise = .5f, Sway = .2f, Drag = .3f, Heart = 0f, Solid = .25f },
         new(Shape.Wisp, 12, 1.3f, new(.025f, .05f), [X(0, -.2f, lean * .3f), X(0, -1f, lean * 1.4f)], [C(.6f, .95f, 1f), C(.9f, 1f, .95f)]) { Spread = .2f, Rise = .6f, Drift = .3f, Sway = .3f, Heart = 1.6f, Torn = 0f }],
        C(.65f, .92f, 1f), X(0, -.6f, lean * .8f), .7f);

    /// <summary>The fists are gloves in EverQuest, so nothing is held.</summary>
    internal const string Fists = "it159", FistsItem = "celestial_fists_10652";

    /// <summary>The look of an item, or of any item with this model when none is named, or "".</summary>
    internal static string NameOf(string model, string item) => item == "earthcaller" ? "earth" : All.ContainsKey(model) ? model.ToLowerInvariant() : "";

    internal static Look? Get(string name) => All.GetValueOrDefault(name);
}
