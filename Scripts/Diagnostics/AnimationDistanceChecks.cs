using CampCheck.Game;
using CampCheck.Game.Content;
using CampCheck.UI;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>How far away bodies move. CAMP_CHECK_FEEL_ONLY=animations in a private world, CAMP_CHECK_ONLINE_ONLY=animations on a server.</summary>
internal static class AnimationDistanceChecks
{
    internal static async Task World(GameplaySession game, WorldSession world, Action<bool, string> check, Func<string, Task> capture)
    {
        async Task Frames(int n) { for (int i = 0; i < n; i++) await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame); }
        var (actors, settings, player) = (game.Actors, game.Settings, world.Player!);
        var slider = game.Escape.AnimationDistanceForTest;
        player.InputEnabled = false;
        game.Character.DebugUnkillable = true;
        game.SelectTarget(null);
        // Here only the distance counts. Whether they are in view is UnseenChecks' business.
        ContentWorldRenderer.RestsUnseen = false;

        float Far(SpawnedNpc n) => world.CameraRig.Camera.GlobalPosition.DistanceTo(new(n.WorldX, n.WorldY, n.WorldZ));
        bool Moves(SpawnedNpc n) => actors.Animation(n.Id).Player.Active;
        // At rest, because a blow shows at any distance.
        SpawnedNpc[] Living() => game.Content.Npcs.Where(n => n is { IsAlive: true, IsPlayer: false, Unseen: false } && !ArenaFight.Flies(n.Id) && actors.BodyOf(n.Id) != null).ToArray();

        async Task Holds(float meters)
        {
            slider.Value = meters;
            await Frames(5);
            // Those at the very edge may cross it between two looks.
            var near = Living().Where(n => Far(n) < meters - 3).ToArray();
            var far = Living().Where(n => Far(n) > meters + 3).ToArray();
            int still = near.Count(n => !Moves(n)), moving = far.Count(Moves);
            check(settings.AnimationDistanceMeters == meters && new GameSettings().AnimationDistanceMeters == meters, $"{meters:0} m counts at once and is saved");
            check(still == 0 && moving <= far.Length / 20, $"at {meters:0} m all {near.Length} within move, and {far.Length - moving} of {far.Length} beyond hold still");
        }

        // Where creatures stand at every distance.
        var all = Living();
        float[] steps = [40, 140, 300, 500];
        int Rings(SpawnedNpc c) => steps.Append(5000f).Zip(steps.Prepend(0f), (to, from) => all.Count(n => new Vector2(n.WorldX - c.WorldX, n.WorldZ - c.WorldZ).Length() is var d && d > from + 5 && d < to - 5)).Count(k => k > 0);
        var middle = all.MaxBy(Rings)!;
        player.TeleportTo(new Vector3(middle.WorldX + 3, world.ClosestFloor(middle.WorldX + 3, middle.WorldZ, middle.WorldY, 1e5f, middle.WorldY) + .05f, middle.WorldZ));
        await Frames(30);
        check(Rings(middle) >= 4, $"{all.Length} creatures stand at {Rings(middle)} of {steps.Length + 1} distances");
        foreach (float meters in steps) await Holds(meters);

        // The clip itself has to go on, not only its switch.
        slider.Value = 40;
        await Frames(5);
        var one = Living().Where(n => Far(n) is > 60 and < 450 && !Moves(n)).MinBy(Far);
        check(one != null, "a creature beyond 40 m holds still");
        if (one != null)
        {
            double At() => actors.Animation(one.Id).Player.CurrentAnimationPosition;
            double before = At();
            await Frames(20);
            check(At() == before, $"{one.Name}, {Far(one):0} m away, stays in its pose");
            game.SelectTarget(one);
            await Frames(20);
            check(Moves(one) && At() != before, "as a target it moves");
            game.SelectTarget(null);
            await Frames(5);
            check(!Moves(one), "and stops once it is no target");
            slider.Value = GameSettings.MaxAnimationDistanceMeters;
            before = At();
            await Frames(20);
            check(Moves(one) && At() != before, $"with {GameSettings.MaxAnimationDistanceMeters:0} m it moves");
        }

        foreach (var preset in GraphicsPreset.All)
        {
            game.Escape.PresetsForTest[preset.Name].EmitSignal(BaseButton.SignalName.Pressed);
            await Frames(2);
            check(actors.AnimationMeters == preset.AnimationDistance && slider.Value == preset.AnimationDistance && GraphicsPreset.Of(new GameSettings()) == preset, $"{preset.Name} animates up to {preset.AnimationDistance:0} m");
            // As saved before there was this setting.
            var file = new ConfigFile();
            file.Load(GameSettings.ConfigPath);
            file.EraseSectionKey("settings", "animation_distance_meters");
            file.Save(GameSettings.ConfigPath);
            check(GraphicsPreset.Of(new GameSettings()) == preset, $"older settings with {preset.Name} still have it");
        }
        GraphicsPreset.Usual.ApplyTo(settings);
        settings.Save();
        settings.Apply();
        game.Escape.OpenOptions();
        game.Escape.SelectTab("graphics");
        await Frames(3);
        for (Node? up = slider; up != null; up = up.GetParent()) if (up is ScrollContainer scroll) { scroll.EnsureControlVisible(slider); break; }
        await capture("animation-distance");
        game.Escape.Close();
        ContentWorldRenderer.RestsUnseen = true;
        player.InputEnabled = true;
    }
}
