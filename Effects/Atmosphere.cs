using Crynxsoft.Core;
using Microsoft.Xna.Framework;

namespace Crynxsoft.Effects;

/// <summary>Bounded, deterministic presentation particles. Coordinates are world space.</summary>
public sealed class Atmosphere
{
    public const int Capacity = 128;
    private readonly Particle[] _particles = new Particle[Capacity];
    private uint _random = 98137;
    private int _attempt;
    private float _spawnTime;
    public int Count { get; private set; }
    public Particle Get(int index) => _particles[index];

    public readonly record struct Particle(Vector2 Position, Vector2 Velocity, float Life, int Kind);

    public void Update(float seconds, GameSession session, bool reduced)
    {
        if (_attempt != session.AttemptNumber)
        {
            _attempt = session.AttemptNumber;
            Count = 0;
            _spawnTime = 0;
            _random = 98137;
            return;
        }
        if (session.State != GameState.Playing) return;
        int retained = 0;
        for (int i = 0; i < Count; i++)
        {
            Particle p = _particles[i];
            if (p.Life > seconds)
                _particles[retained++] = p with { Position = p.Position + p.Velocity * seconds, Life = p.Life - seconds };
        }
        Count = retained;
        _spawnTime += seconds;
        float interval = reduced ? 0.15f : 0.025f;
        if (_spawnTime < interval || Count >= (reduced ? 32 : Capacity)) return;
        _spawnTime %= interval;
        int section = 0;
        var sections = session.Level.Definition.Sections;
        for (int i = 0; i < sections.Count; i++)
            if (session.Player.Position.X >= sections[i].MinX) section = i;
        Vector2 start = session.Camera.Position + new Vector2(Next() * 1280, Next() * 720);
        bool rain = section == 1;
        _particles[Count++] = new Particle(start, rain ? new Vector2(-80, 460) : new Vector2(10 + Next() * 15, -12),
            rain ? 1.6f : 3.5f, rain ? 1 : 0);
    }

    private float Next()
    {
        _random ^= _random << 13;
        _random ^= _random >> 17;
        _random ^= _random << 5;
        return (_random & 65535) / 65535f;
    }
}
