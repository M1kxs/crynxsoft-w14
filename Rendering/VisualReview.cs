using System.Diagnostics;
using Crynxsoft.Animation;
using Crynxsoft.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Crynxsoft.Rendering;

/// <summary>Opt-in development capture of recorded production inputs through Game1.</summary>
public sealed class VisualReview
{
    private readonly IReadOnlyList<KeyboardState> _inputs;
    private readonly string _directory;
    private readonly HashSet<string> _captured = new();
    private readonly List<double> _renderMilliseconds = new();
    private int _input;
    private long _renderStart;

    public VisualReview(IReadOnlyList<KeyboardState> inputs, string directory)
    {
        _inputs = inputs;
        _directory = Path.GetFullPath(directory);
        Directory.CreateDirectory(_directory);
    }

    public KeyboardState NextKeyboard() => _input < _inputs.Count ? _inputs[_input++] : new KeyboardState();
    public void BeginRender() => _renderStart = Stopwatch.GetTimestamp();

    public bool AfterDraw(GraphicsDevice device, GameSession session, PlayerPose pose)
    {
        _renderMilliseconds.Add(Stopwatch.GetElapsedTime(_renderStart).TotalMilliseconds);
        if (_captured.Count == 0) Capture("startup");
        if (session.State == GameState.Playing)
        {
            Capture("pose-" + pose.ToString().ToLowerInvariant());
            if (session.Player.FacingDirection < 0) Capture("facing-left");
            for (int i = 0; i < session.Level.Definition.Sections.Count; i++)
            {
                var section = session.Level.Definition.Sections[i];
                if (session.Player.Position.X > section.MinX + 400 && session.Player.Position.X < section.MaxX)
                    Capture($"section-{i + 1}");
            }
            if (session.AttemptNumber > 1 && session.ElapsedSeconds == 0) Capture($"restart-{session.AttemptNumber}");
        }
        else Capture(session.State == GameState.Victory ? "victory" : "defeat-" + session.DefeatReason.ToString().ToLowerInvariant());
        if (_input < _inputs.Count) return false;
        _renderMilliseconds.Sort();
        double p50 = _renderMilliseconds[_renderMilliseconds.Count / 2];
        double p95 = _renderMilliseconds[(int)(_renderMilliseconds.Count * 0.95)];
        File.WriteAllText(Path.Combine(_directory, "native-render-review.txt"),
            $"Actual Game1 rendering at1280x720. {_input} recorded-input updates, {_captured.Count} captures.\n" +
            $"CPU render submission p50={p50:F3}ms, p95={p95:F3}ms, excluding capture readback.\n" +
            "Replay uses fixed1/60 simulation input steps with uncapped presentation. These timings do not measure normal vsync FPS or GPU completion.\n" +
            $"Final state {session.State}, reason {session.DefeatReason}, attempt {session.AttemptNumber}.\n" +
            "Screenshots are actual native rendering of deterministic production input replay. No player teleport is used.\n");
        return true;

        void Capture(string name)
        {
            if (!_captured.Add(name)) return;
            var data = new Color[1280 * 720];
            device.GetBackBufferData(data);
            using var image = new Texture2D(device, 1280, 720);
            image.SetData(data);
            using var file = File.Create(Path.Combine(_directory, name + ".png"));
            image.SaveAsPng(file, 1280, 720);
        }
    }
}
