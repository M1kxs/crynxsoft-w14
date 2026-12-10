using Crynxsoft.Animation;
using Crynxsoft.Core;
using Crynxsoft.Effects;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Crynxsoft.Rendering;

public sealed class SceneRenderer
{
    private readonly GameAssets _assets;
    private readonly PlayerAnimationController _animation = new();
    private readonly Atmosphere _atmosphere = new();
    private readonly Rectangle[] _dashTakeoffs;
    private readonly (string Name, string Guidance, Vector2 Position)[] _sectionSigns;
    public bool ReducedEffects { get; set; }
    public PlayerAnimationController Animation => _animation;
    public Atmosphere Atmosphere => _atmosphere;

    public SceneRenderer(GameAssets assets, Crynxsoft.World.Level level)
    {
        _assets = assets;
        _dashTakeoffs = level.Definition.Route.Where(link => link.Dash)
            .Select(link => level.Definition.Platform(link.FromId)).ToArray();
        _sectionSigns = level.Definition.Sections.Select(section =>
            (section.Name, section.Guidance, new Vector2(section.MinX + 48,
                level.Definition.Platforms.First(platform => platform.Bounds.X >= section.MinX
                    && platform.Bounds.X < section.MaxX).Bounds.Top - 180))).ToArray();
    }

    public void Update(float seconds, GameSession session)
    {
        _animation.Update(seconds, session);
        _atmosphere.Update(seconds, session, ReducedEffects);
    }

    public void DrawBackground(SpriteBatch batch, GameSession session)
    {
        batch.Begin(samplerState: SamplerState.LinearClamp);
        var sections = session.Level.Definition.Sections;
        float centre = session.Camera.Position.X + 640;
        bool painted = false;
        for (int i = 0; i < sections.Count; i++)
        {
            var section = sections[i];
            float opacity = VisualComposition.SectionWeight(centre, section.MinX, section.MaxX, i, sections.Count);
            if (opacity <= 0) continue;
            float offset = Math.Clamp((centre - (section.MinX + section.MaxX) * 0.5f) * 0.05f, -128, 128);
            int y = -72 - (int)Math.Clamp((session.Camera.Position.Y - 550) * 0.03f, -35, 35);
            batch.Draw(_assets.Backgrounds[i], new Rectangle(-128 - (int)offset, y, 1536, 864), Color.White * (painted ? opacity : 1));
            painted = true;
        }
        // Isolated architectural groups move independently of the distant painted plates.
        int groupWidth = _assets.Layers.Width / 3;
        int groupHeight = _assets.Layers.Height / 2;
        var midground = VisualComposition.MidgroundIndices(session.Camera.Position.X, session.Camera.ViewportWidth);
        for (int i = midground.Start; i < midground.End; i++)
        {
            Vector2 point = VisualComposition.LayerPosition(new Vector2(i * VisualComposition.MidgroundSpacing, 160),
                session.Camera.Position, VisualComposition.MidgroundFactor);
            var source = new Rectangle(i % 3 * groupWidth, i % 2 * groupHeight, groupWidth, groupHeight);
            batch.Draw(_assets.Layers, new Rectangle((int)point.X, (int)point.Y + 260, VisualComposition.MidgroundWidth, 340), source,
                new Color(90, 114, 139) * 0.45f);
        }
        if (!ReducedEffects)
        {
            for (int i = 0; i < 3; i++)
            {
                float drift = MathF.Sin((float)session.ElapsedSeconds * 0.06f + i) * 70;
                batch.Draw(_assets.Effects, new Rectangle(i * 500 - 200 + (int)drift, 440 + i * 22, 750, 130),
                    EffectRegion(1), new Color(140, 180, 205) * 0.035f);
            }
        }
        batch.End();
    }

    public void DrawWorld(SpriteBatch batch, GameSession session)
    {
        batch.Begin(samplerState: SamplerState.LinearClamp, transformMatrix: session.Camera.TransformMatrix);
        Rectangle visible = session.Camera.VisibleWorldBounds;
        int rowHeight = _assets.Platforms.Height / 4;
        for (int i = 0; i < session.Level.Platforms.Count; i++)
        {
            Rectangle solid = session.Level.Platforms[i].Bounds;
            var drawing = new Rectangle(solid.X, solid.Y, solid.Width, Math.Max(solid.Height + 20, 84));
            if (!drawing.Intersects(visible)) continue;
            int style = i % 4;
            var source = new Rectangle(0, style * rowHeight, _assets.Platforms.Width, rowHeight);
            batch.Draw(_assets.Platforms, drawing, source, Color.White);
        }

        Rectangle relayBounds = session.Relay.Bounds;
        if (relayBounds.Intersects(visible))
        {
            int half = _assets.Relay.Width / 2;
            var source = new Rectangle(session.Relay.IsActivated ? half : 0, 0, half, _assets.Relay.Height);
            batch.Draw(_assets.Relay, relayBounds, source, Color.White);
        }
        foreach (var drone in session.Level.Drones)
        {
            if (!drone.Bounds.Intersects(visible)) continue;
            Vector2 anchor = VisualComposition.SpriteAnchor(drone.Position, drone.Width, drone.Height);
            batch.Draw(_assets.Drone, anchor, null, Color.White, 0,
                new Vector2(_assets.Drone.Width * 0.5f, _assets.Drone.Height),
                new Vector2(56f / _assets.Drone.Width, 44f / _assets.Drone.Height),
                drone.Direction < 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0);
        }

        var player = session.Player;
        SpriteEffects facing = player.FacingDirection < 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
        for (int i = 0; i < session.Trails.Count; i++)
        {
            DrawPlayer(batch, session.Trails.GetPosition(i), facing, new Color(67, 210, 232) * session.Trails.GetOpacity(i));
        }
        DrawPlayer(batch, player.Position, facing, Color.White);
        for (int i = 0; i < _atmosphere.Count; i++)
        {
            var particle = _atmosphere.Get(i);
            Rectangle source = EffectRegion(particle.Kind == 1 ? 3 : 2);
            Vector2 size = particle.Kind == 1 ? new Vector2(2, 20) : new Vector2(6, 6);
            batch.Draw(_assets.Effects, new Rectangle((int)particle.Position.X, (int)particle.Position.Y,
                (int)size.X, (int)size.Y), source, Color.LightSteelBlue * (ReducedEffects ? 0.15f : 0.3f));
        }

        // Small section signs retain essential traversal guidance in world coordinates.
        foreach (var sign in _sectionSigns)
        {
            if (Math.Abs(sign.Position.X - visible.Center.X) > 1000) continue;
            batch.DrawString(_assets.Font, sign.Name, sign.Position, new Color(190, 208, 221),
                0, Vector2.Zero, 0.58f, SpriteEffects.None, 0);
            batch.DrawString(_assets.Font, sign.Guidance, sign.Position + new Vector2(0, 25), Color.LightCyan,
                0, Vector2.Zero, 0.42f, SpriteEffects.None, 0);
        }
        foreach (Rectangle takeoff in _dashTakeoffs)
        {
            if (Math.Abs(takeoff.Right - visible.Center.X) < 1000)
                batch.DrawString(_assets.Font, "RUN / JUMP / SHIFT", new Vector2(takeoff.Right - 260, takeoff.Top - 100),
                    Color.LightCyan, 0, Vector2.Zero, 0.7f, SpriteEffects.None, 0);
        }
        batch.End();

        DrawLights(batch, session);
        DrawForeground(batch, session);
    }

    private void DrawPlayer(SpriteBatch batch, Vector2 position, SpriteEffects facing, Color colour)
    {
        batch.Draw(_assets.Player, VisualComposition.SpriteAnchor(position, 32, 64),
            VisualComposition.FrameRegion(_animation.Frame), colour, 0, new Vector2(128, 244),
            1f / 3f, facing, 0);
    }

    private Rectangle EffectRegion(int index)
    {
        int width = _assets.Effects.Width / 4;
        return new Rectangle(index * width, 0, width, _assets.Effects.Height);
    }

    private void DrawLights(SpriteBatch batch, GameSession session)
    {
        batch.Begin(blendState: BlendState.Additive, samplerState: SamplerState.LinearClamp,
            transformMatrix: session.Camera.TransformMatrix);
        Vector2 centre = session.Player.Center;
        Glow(batch, centre, session.Player.IsDashing ? 140 : 72, new Color(55, 190, 220) * 0.16f);
        var visible = session.Camera.VisibleWorldBounds;
        foreach (var drone in session.Level.Drones)
            if (drone.Bounds.Intersects(visible))
                Glow(batch, drone.Position + new Vector2(24, 17), 50, new Color(255, 65, 90) * 0.18f);
        if (session.Relay.Bounds.Intersects(visible))
            Glow(batch, session.Relay.Bounds.Center.ToVector2(), session.Relay.IsActivated ? 320 : 190,
                Color.Cyan * (session.Relay.IsActivated ? 0.24f : 0.14f));
        batch.End();
    }

    private void Glow(SpriteBatch batch, Vector2 centre, int size, Color colour) =>
        batch.Draw(_assets.Effects, new Rectangle((int)centre.X - size / 2, (int)centre.Y - size / 2, size, size),
            EffectRegion(0), colour);

    private void DrawForeground(SpriteBatch batch, GameSession session)
    {
        batch.Begin(samplerState: SamplerState.LinearClamp);
        int width = _assets.Layers.Width / 3, height = _assets.Layers.Height / 2;
        float offset = session.Camera.Position.X * 1.1f % 1900;
        var source = new Rectangle(2 * width, height, width, height);
        for (int i = 0; i < 2; i++)
            batch.Draw(_assets.Layers, new Rectangle((int)(i * 1900 - offset), 628, 460, 270), source,
                new Color(8, 15, 25) * 0.75f);
        batch.End();
    }
}
