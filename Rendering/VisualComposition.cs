using Microsoft.Xna.Framework;

namespace Crynxsoft.Rendering;

/// <summary>Pure rendering calculations, expressed in the existing logical world units.</summary>
public static class VisualComposition
{
    public const int FrameSize = 256;
    public static Vector2 SpriteAnchor(Vector2 position, int width, int height) =>
        position + new Vector2(width * 0.5f, height);

    public static Vector2 LayerPosition(Vector2 anchor, Vector2 camera, Vector2 factor) => anchor - camera * factor;

    public const int MidgroundSpacing = 620;
    public const int MidgroundWidth = 440;
    public static readonly Vector2 MidgroundFactor = new(0.5f, 0.15f);

    public static (int Start, int End) MidgroundIndices(float cameraX, int viewportWidth)
    {
        float offset = cameraX * MidgroundFactor.X;
        int start = Math.Max(0, (int)MathF.Floor((offset - MidgroundWidth) / MidgroundSpacing) + 1);
        int end = (int)MathF.Ceiling((offset + viewportWidth) / MidgroundSpacing);
        return (start, end);
    }

    public static float SectionWeight(float cameraCentreX, int start, int end, int section, int sectionCount)
    {
        const float blend = 256f;
        float enter = section == 0 ? 1 : MathHelper.Clamp((cameraCentreX - start + blend) / (blend * 2), 0, 1);
        float exit = section == sectionCount - 1 ? 1 : MathHelper.Clamp((end + blend - cameraCentreX) / (blend * 2), 0, 1);
        return MathF.Min(enter, exit);
    }

    public static Rectangle FrameRegion(int frame) => new(frame % 8 * FrameSize, frame / 8 * FrameSize, FrameSize, FrameSize);
}
