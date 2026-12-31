using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace WormsMonoGame
{
    /// <summary>
    /// Fuente bitmap 5x7 dibujada con rectangulos. Evita depender de un SpriteFont y del
    /// Content Pipeline (MGCB). Solo mayusculas, digitos y algunos signos.
    /// </summary>
    public static class PixelFont
    {
        private static readonly Dictionary<char, string> glyphs = Build();

        private static Dictionary<char, string> Build()
        {
            Dictionary<char, string> g = new Dictionary<char, string>();
            g['A'] = "01110/10001/10001/11111/10001/10001/10001";
            g['B'] = "11110/10001/10001/11110/10001/10001/11110";
            g['C'] = "01110/10001/10000/10000/10000/10001/01110";
            g['D'] = "11110/10001/10001/10001/10001/10001/11110";
            g['E'] = "11111/10000/10000/11110/10000/10000/11111";
            g['F'] = "11111/10000/10000/11110/10000/10000/10000";
            g['G'] = "01110/10001/10000/10111/10001/10001/01111";
            g['H'] = "10001/10001/10001/11111/10001/10001/10001";
            g['I'] = "01110/00100/00100/00100/00100/00100/01110";
            g['J'] = "00111/00010/00010/00010/00010/10010/01100";
            g['K'] = "10001/10010/10100/11000/10100/10010/10001";
            g['L'] = "10000/10000/10000/10000/10000/10000/11111";
            g['M'] = "10001/11011/10101/10101/10001/10001/10001";
            g['N'] = "10001/11001/10101/10011/10001/10001/10001";
            g['O'] = "01110/10001/10001/10001/10001/10001/01110";
            g['P'] = "11110/10001/10001/11110/10000/10000/10000";
            g['Q'] = "01110/10001/10001/10001/10101/10010/01101";
            g['R'] = "11110/10001/10001/11110/10100/10010/10001";
            g['S'] = "01111/10000/10000/01110/00001/00001/11110";
            g['T'] = "11111/00100/00100/00100/00100/00100/00100";
            g['U'] = "10001/10001/10001/10001/10001/10001/01110";
            g['V'] = "10001/10001/10001/10001/10001/01010/00100";
            g['W'] = "10001/10001/10001/10101/10101/11011/10001";
            g['X'] = "10001/10001/01010/00100/01010/10001/10001";
            g['Y'] = "10001/10001/01010/00100/00100/00100/00100";
            g['Z'] = "11111/00001/00010/00100/01000/10000/11111";
            g['0'] = "01110/10001/10011/10101/11001/10001/01110";
            g['1'] = "00100/01100/00100/00100/00100/00100/01110";
            g['2'] = "01110/10001/00001/00010/00100/01000/11111";
            g['3'] = "11110/00001/00001/01110/00001/00001/11110";
            g['4'] = "00010/00110/01010/10010/11111/00010/00010";
            g['5'] = "11111/10000/11110/00001/00001/10001/01110";
            g['6'] = "00110/01000/10000/11110/10001/10001/01110";
            g['7'] = "11111/00001/00010/00100/01000/01000/01000";
            g['8'] = "01110/10001/10001/01110/10001/10001/01110";
            g['9'] = "01110/10001/10001/01111/00001/00010/01100";
            g['.'] = "00000/00000/00000/00000/00000/01100/01100";
            g[','] = "00000/00000/00000/00000/01100/00100/01000";
            g[':'] = "00000/01100/01100/00000/01100/01100/00000";
            g['-'] = "00000/00000/00000/11111/00000/00000/00000";
            g['+'] = "00000/00100/00100/11111/00100/00100/00000";
            g['!'] = "00100/00100/00100/00100/00100/00000/00100";
            g['?'] = "01110/10001/00001/00010/00100/00000/00100";
            g['/'] = "00001/00010/00010/00100/01000/01000/10000";
            g['%'] = "11001/11010/00010/00100/01000/01011/10011";
            g['\''] = "00100/00100/01000/00000/00000/00000/00000";
            g['('] = "00010/00100/01000/01000/01000/00100/00010";
            g[')'] = "01000/00100/00010/00010/00010/00100/01000";
            g[' '] = "00000/00000/00000/00000/00000/00000/00000";
            return g;
        }

        public static int Measure(string text, int scale)
        {
            return text.Length * 6 * scale;
        }

        public static void Draw(SpriteBatch sb, string text, Vector2 position, Color color, int scale)
        {
            if (text == null) return;
            text = text.ToUpperInvariant();
            float x = (int)position.X;
            int y = (int)position.Y;
            for (int i = 0; i < text.Length; i++)
            {
                string glyph;
                if (!glyphs.TryGetValue(text[i], out glyph)) glyph = glyphs['?'];
                string[] rows = glyph.Split('/');
                for (int row = 0; row < 7; row++)
                {
                    for (int col = 0; col < 5; col++)
                    {
                        if (rows[row][col] == '1')
                            sb.Draw(Assets.Pixel, new Rectangle((int)x + col * scale, y + row * scale, scale, scale), color);
                    }
                }
                x += 6 * scale;
            }
        }

        public static void DrawCentered(SpriteBatch sb, string text, Vector2 center, Color color, int scale)
        {
            Draw(sb, text, new Vector2(center.X - Measure(text, scale) / 2f, center.Y - 3.5f * scale), color, scale);
        }

        /// <summary>Caja oscura con borde claro y texto (equivale a roundRect + fillText del original).</summary>
        public static void DrawLabel(SpriteBatch sb, string text, Vector2 center, Color textColor, int scale)
        {
            int w = Measure(text, scale) + 6;
            int h = 7 * scale + 6;
            Rectangle r = new Rectangle((int)center.X - w / 2, (int)center.Y - h / 2, w, h);
            Assets.FillRect(sb, r, new Color(26, 17, 16));
            Assets.DrawRectOutline(sb, r, new Color(238, 238, 238));
            DrawCentered(sb, text, center, textColor, scale);
        }
    }
}
