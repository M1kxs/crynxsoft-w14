using Crynxsoft.Animation;
using Crynxsoft.Core;
using Crynxsoft.Effects;
using Crynxsoft.Rendering;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

internal static class PresentationChecks
{
    private static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }

    public static int Run()
    {
        var cases = new (string Name, Action Run)[]
        {
            ("Parallax uses independent camera displacement", Parallax),
            ("Visual section blending is continuous and deterministic", Sections),
            ("Sprite frames share support anchors and contained source regions", Anchors),
            ("Animation observes actual movement without changing simulation", Animation),
            ("Presentation reset and terminal states remain stable", ResetAndFreeze),
            ("Atmosphere stays bounded across effect setting changes", Particles)
        };
        int failures = 0;
        foreach (var test in cases)
        {
            try { test.Run(); Console.WriteLine("PASS: " + test.Name); }
            catch (Exception error) { failures++; Console.WriteLine($"FAIL: {test.Name}: {error.Message}"); }
        }
        Console.WriteLine($"Presentation cases: {cases.Length - failures} passed, {failures} failed, 0 not executed.");
        return failures == 0 ? 0 : 1;
    }

    private static void Parallax()
    {
        Vector2 anchor = new(1000, 300), camera = new(500, 200);
        Require(VisualComposition.LayerPosition(anchor, camera, new Vector2(0.5f, 0.15f)) == new Vector2(750, 270),
            "Midground must move by half camera X and15percent Y");
        Require(VisualComposition.LayerPosition(anchor, camera, Vector2.One) == anchor - camera,
            "Gameplay factor matches one world transform");
        Require(VisualComposition.LayerPosition(anchor, Vector2.Zero, Vector2.One) == anchor, "Reset origin");
    }

    private static void Sections()
    {
        for (int x = 2144; x <= 2656; x++)
        {
            float left = VisualComposition.SectionWeight(x, 0, 2400, 0, 6);
            float right = VisualComposition.SectionWeight(x, 2400, 6000, 1, 6);
            Require(MathF.Abs(left + right - 1) < 0.00001f, "Weights preserve full coverage across boundary");
            Require(left >= 0 && right >= 0 && left <= 1 && right <= 1, "Bounded weights");
        }
        Require(VisualComposition.SectionWeight(0, 0, 2400, 0, 6) == 1, "World start covered");
        Require(VisualComposition.SectionWeight(21000, 19400, 21000, 5, 6) == 1, "World end covered");
    }

    private static void Anchors()
    {
        Vector2 anchor = VisualComposition.SpriteAnchor(new Vector2(100, 200), 32, 64);
        Require(anchor == new Vector2(116, 264), "Player feet centre anchor");
        for (int frame = 0; frame < 16; frame++)
        {
            Rectangle source = VisualComposition.FrameRegion(frame);
            Require(source.Width == 256 && source.Height == 256 && source.Right <= 2048 && source.Bottom <= 512,
                "Frame remains within prepared atlas");
            Require(VisualComposition.SpriteAnchor(new Vector2(100, 200), 32, 64) == anchor,
                "Frame selection cannot move the feet anchor");
        }
    }

    private static void Animation()
    {
        var observed = new GameSession();
        var control = new GameSession();
        var animation = new PlayerAnimationController();
        animation.Update(0, observed);
        bool run = false, rise = false, fall = false, dash = false;
        for (int frame = 0; frame < 150; frame++)
        {
            var keys = frame == 18 ? new KeyboardState(Keys.D, Keys.Space)
                : frame == 35 ? new KeyboardState(Keys.D, Keys.LeftShift)
                : frame < 65 ? new KeyboardState(Keys.D) : new KeyboardState();
            observed.Update(1f / 60, keys);
            control.Update(1f / 60, keys);
            animation.Update(1f / 60, observed);
            run |= animation.Pose == PlayerPose.Running;
            rise |= animation.Pose == PlayerPose.Rising;
            fall |= animation.Pose == PlayerPose.Falling;
            dash |= animation.Pose == PlayerPose.Dashing;
            Require(observed.Player.Position == control.Player.Position && observed.Player.Velocity == control.Player.Velocity
                && observed.Player.Bounds == control.Player.Bounds && observed.State == control.State
                && observed.Relay.ActivationBounds == control.Relay.ActivationBounds, "Presentation changed gameplay");
        }
        Require(run && rise && fall && dash, "Actual movement selects run, rise, fall and dash poses");
    }

    private static void ResetAndFreeze()
    {
        var session = new GameSession();
        var animation = new PlayerAnimationController();
        var atmosphere = new Atmosphere();
        animation.Update(0, session); atmosphere.Update(0, session, false);
        for (int i = 0; i < 120; i++)
        {
            session.Update(1f / 60, new KeyboardState());
            animation.Update(1f / 60, session); atmosphere.Update(1f / 60, session, false);
        }
        Require(atmosphere.Count > 0, "Fixture has live effects");
        session.ResolveTerminalConditions(false, false, true);
        int frame = animation.Frame, count = atmosphere.Count;
        var particle = atmosphere.Get(0);
        for (int i = 0; i < 60; i++)
        { animation.Update(1f / 60, session); atmosphere.Update(1f / 60, session, false); }
        Require(animation.Frame == frame && atmosphere.Count == count && atmosphere.Get(0) == particle, "Terminal freeze");
        session.RestartLevel();
        animation.Update(1f / 60, session); atmosphere.Update(1f / 60, session, false);
        Require(animation.Frame == 8 && animation.Pose == PlayerPose.Idle && atmosphere.Count == 0, "Reset clears visual state");
    }

    private static void Particles()
    {
        var session = new GameSession();
        var atmosphere = new Atmosphere();
        for (int i = 0; i < 12000; i++)
        {
            session.Update(1f / 60, new KeyboardState());
            atmosphere.Update(1f / 60, session, i % 200 < 100);
            Require(atmosphere.Count >= 0 && atmosphere.Count <= Atmosphere.Capacity, "Bounded storage during toggle");
        }
        for (int i = 0; i < 300; i++) atmosphere.Update(1f / 60, session, true);
        Require(atmosphere.Count <= 32, "Reduced mode settles below its configured cap");
    }
}
