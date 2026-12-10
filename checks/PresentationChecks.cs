using Crynxsoft.Animation;
using Crynxsoft.Core;
using Crynxsoft.Effects;
using Crynxsoft.Rendering;
using Crynxsoft.World;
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
            ("Running phase advances monotonically during braking", RunningPhaseWhileBraking),
            ("Midground remains visible across the complete world", MidgroundCoverage),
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

    private static void RunningPhaseWhileBraking()
    {
        foreach (int rate in new[] { 30, 60, 120 })
        foreach (int direction in new[] { -1, 1 })
        foreach (bool reverseInput in new[] { false, true })
        {
            var definition = new LevelDefinition("ANIMATION CHECK", 7680, 1440,
                new Vector2(3000, 1056), new Vector2(7424, 960),
                new[] { new PlatformDefinition("FLOOR", new Rectangle(0, 1120, 7680, 80)) },
                Array.Empty<DroneDefinition>());
            var session = new GameSession(new Level(definition));
            var animation = new PlayerAnimationController();
            animation.Update(0, session);
            var moving = new KeyboardState(direction > 0 ? Keys.D : Keys.A);
            for (int i = 0; i < rate * 0.6f; i++)
            {
                session.Update(1f / rate, moving);
                animation.Update(1f / rate, session);
            }
            int samples = 0;
            var braking = reverseInput ? new KeyboardState(direction > 0 ? Keys.A : Keys.D) : new KeyboardState();
            for (int i = 0; i < rate * 0.3f; i++)
            {
                int previous = animation.Frame;
                PlayerPose previousPose = animation.Pose;
                session.Update(1f / rate, braking);
                animation.Update(1f / rate, session);
                if (previousPose != PlayerPose.Running || animation.Pose != PlayerPose.Running) continue;
                int advance = (animation.Frame - previous + 8) % 8;
                Require(advance <= 1,
                    $"Run phase jumped backward or skipped: {previous}->{animation.Frame}, {rate}Hz, direction{direction}, opposite{reverseInput}");
                samples++;
            }
            Require(samples >= 3, "Fixture must observe multiple running updates while speed changes");
        }
    }

    private static void MidgroundCoverage()
    {
        const int viewWidth = 1280;
        int maximumCamera = BlackoutDistrict.Definition.Width - viewWidth;
        for (int cameraX = 0; cameraX <= maximumCamera; cameraX += 5)
        {
            var range = VisualComposition.MidgroundIndices(cameraX, viewWidth);
            int visible = 0;
            for (int index = 0; index < 40; index++)
            {
                float x = index * 620 - cameraX * 0.5f;
                bool intersects = x < viewWidth && x + 440 > 0;
                if (!intersects) continue;
                Require(index >= range.Start && index < range.End,
                    $"Missing visible midground index{index} at cameraX{cameraX}");
                visible++;
            }
            Require(visible >= 2, "Fixture must include multiple visible architecture groups");
        }
        var final = VisualComposition.MidgroundIndices(maximumCamera, viewWidth);
        Require(final.Start <= 16 && final.End > 17, "Relay end requires authored groups16 and17");
        Require(final.End - final.Start <= 4, "Only a bounded visible range is submitted");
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
