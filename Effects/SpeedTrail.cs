using Crynxsoft.Core;
using Crynxsoft.Entities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Crynxsoft.Effects;

public sealed class SpeedTrail
{
    private struct Afterimage
    {
        public Vector2 Position;
        public float Age;
        public bool Dash;
    }

    private readonly Afterimage[] _images = new Afterimage[Tuning.MaxTrailCount];
    private float _spawnElapsed;
    public int Count { get; private set; }

    public Vector2 GetPosition(int index)
    {
        if ((uint)index >= (uint)Count) throw new ArgumentOutOfRangeException(nameof(index));
        return _images[index].Position;
    }

    public float GetOpacity(int index)
    {
        if ((uint)index >= (uint)Count) throw new ArgumentOutOfRangeException(nameof(index));
        Afterimage image = _images[index];
        return Tuning.TrailInitialOpacity * (image.Dash ? Tuning.DashTrailOpacityMultiplier : 1f)
            * Math.Clamp(1f - image.Age / Tuning.TrailLifetime, 0f, 1f);
    }

    public void Update(float seconds, Player player)
    {
        if (player.WasResetThisUpdate)
        {
            Clear();
            return;
        }
        int retained = 0;
        for (int i = 0; i < Count; i++)
        {
            Afterimage image = _images[i];
            image.Age += seconds;
            if (image.Age < Tuning.TrailLifetime) _images[retained++] = image;
        }
        Count = retained;
        if (!player.IsDashing && MathF.Abs(player.Velocity.X) <= Tuning.SpeedTrailThreshold)
        {
            _spawnElapsed = 0f;
            return;
        }
        _spawnElapsed += seconds;
        if (_spawnElapsed >= Tuning.TrailSpawnInterval)
        {
            // One sample per update avoids duplicate afterimages after a slow frame; never allocates.
            _spawnElapsed %= Tuning.TrailSpawnInterval;
            if (Count == _images.Length)
            {
                Array.Copy(_images, 1, _images, 0, Count - 1);
                Count--;
            }
            _images[Count++] = new Afterimage { Position = player.Position, Dash = player.IsDashing };
        }
    }

    public void Clear()
    {
        Count = 0;
        _spawnElapsed = 0f;
    }

    public void Draw(SpriteBatch spriteBatch, Texture2D pixel)
    {
        for (int i = 0; i < Count; i++)
        {
            Afterimage image = _images[i];
            var bounds = new Rectangle((int)MathF.Floor(image.Position.X), (int)MathF.Floor(image.Position.Y),
                Tuning.PlayerWidth, Tuning.PlayerHeight);
            spriteBatch.Draw(pixel, bounds, (image.Dash ? Color.LightCyan : Color.Cyan) * GetOpacity(i));
        }
    }
}
