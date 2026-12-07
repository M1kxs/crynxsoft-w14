using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Crynxsoft.UI;

/// <summary>Original 5x7 procedural placeholder alphabet; no font files or content pipeline.</summary>
public static class BitmapFont
{
    private static readonly Dictionary<char, string[]> Glyphs = new()
    {
        ['A']="01110/10001/10001/11111/10001/10001/10001".Split('/'),
        ['B']="11110/10001/10001/11110/10001/10001/11110".Split('/'),
        ['C']="01111/10000/10000/10000/10000/10000/01111".Split('/'),
        ['D']="11110/10001/10001/10001/10001/10001/11110".Split('/'),
        ['E']="11111/10000/10000/11110/10000/10000/11111".Split('/'),
        ['F']="11111/10000/10000/11110/10000/10000/10000".Split('/'),
        ['G']="01111/10000/10000/10111/10001/10001/01111".Split('/'),
        ['H']="10001/10001/10001/11111/10001/10001/10001".Split('/'),
        ['I']="11111/00100/00100/00100/00100/00100/11111".Split('/'),
        ['J']="00111/00010/00010/00010/10010/10010/01100".Split('/'),
        ['K']="10001/10010/10100/11000/10100/10010/10001".Split('/'),
        ['L']="10000/10000/10000/10000/10000/10000/11111".Split('/'),
        ['M']="10001/11011/10101/10101/10001/10001/10001".Split('/'),
        ['N']="10001/11001/10101/10011/10001/10001/10001".Split('/'),
        ['O']="01110/10001/10001/10001/10001/10001/01110".Split('/'),
        ['P']="11110/10001/10001/11110/10000/10000/10000".Split('/'),
        ['Q']="01110/10001/10001/10001/10101/10010/01101".Split('/'),
        ['R']="11110/10001/10001/11110/10100/10010/10001".Split('/'),
        ['S']="01111/10000/10000/01110/00001/00001/11110".Split('/'),
        ['T']="11111/00100/00100/00100/00100/00100/00100".Split('/'),
        ['U']="10001/10001/10001/10001/10001/10001/01110".Split('/'),
        ['V']="10001/10001/10001/10001/10001/01010/00100".Split('/'),
        ['W']="10001/10001/10001/10101/10101/11011/10001".Split('/'),
        ['X']="10001/10001/01010/00100/01010/10001/10001".Split('/'),
        ['Y']="10001/10001/01010/00100/00100/00100/00100".Split('/'),
        ['Z']="11111/00001/00010/00100/01000/10000/11111".Split('/'),
        ['0']="01110/10001/10011/10101/11001/10001/01110".Split('/'),
        ['1']="00100/01100/00100/00100/00100/00100/01110".Split('/'),
        ['2']="01110/10001/00001/00010/00100/01000/11111".Split('/'),
        ['3']="11110/00001/00001/01110/00001/00001/11110".Split('/'),
        ['4']="00010/00110/01010/10010/11111/00010/00010".Split('/'),
        ['5']="11111/10000/10000/11110/00001/00001/11110".Split('/'),
        ['6']="01110/10000/10000/11110/10001/10001/01110".Split('/'),
        ['7']="11111/00001/00010/00100/01000/01000/01000".Split('/'),
        ['8']="01110/10001/10001/01110/10001/10001/01110".Split('/'),
        ['9']="01110/10001/10001/01111/00001/00001/01110".Split('/'),
        [':']="00000/00100/00100/00000/00100/00100/00000".Split('/'),
        ['.']="00000/00000/00000/00000/00000/00110/00110".Split('/'),
        ['-']="00000/00000/00000/11111/00000/00000/00000".Split('/'),
        ['/']="00001/00010/00010/00100/01000/01000/10000".Split('/'),
        [' ']="00000/00000/00000/00000/00000/00000/00000".Split('/')
    };

    public static int Measure(string text, int scale) => Math.Max(0, text.Length * 6 - 1) * scale;
    public static void Draw(SpriteBatch batch, Texture2D pixel, string text, int x, int y, Color color, int scale)
    {
        foreach (char character in text)
        {
            if (!Glyphs.TryGetValue(char.ToUpperInvariant(character), out string[]? glyph))
                throw new ArgumentException($"Unsupported placeholder font character: {character}", nameof(text));
            for (int row = 0; row < 7; row++)
                for (int column = 0; column < 5; column++)
                    if (glyph[row][column] == '1')
                        batch.Draw(pixel, new Rectangle(x + column * scale, y + row * scale, scale, scale), color);
            x += 6 * scale;
        }
    }

    public static void Center(SpriteBatch batch, Texture2D pixel, string text, int centerX, int y, Color color, int scale) =>
        Draw(batch, pixel, text, centerX - Measure(text, scale) / 2, y, color, scale);
}
