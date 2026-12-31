using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace WormsMonoGame
{
    /// <summary>
    /// Version procedural de Waves.ts: agua y olas dibujadas con primitivas
    /// (el original usaba una hoja de sprites que no esta en el repositorio).
    /// </summary>
    public class Waves
    {
        private float phase;
        private static readonly Color Water = new Color(56, 64, 132);       // #384084 como el original
        private static readonly Color WaterLight = new Color(74, 86, 160);

        public void Update()
        {
            phase += (float)(Clock.DeltaMs * 0.003);
        }

        public void DrawSea(SpriteBatch sb, Camera cam, int viewW, int viewH, float seaY, float worldWidth, bool front)
        {
            float x0 = cam.X, x1 = cam.X + viewW;
            float y = seaY - 35 + (front ? 22 : 0);
            Color body = front ? new Color(Water.R, Water.G, Water.B, (byte)170) : Water;

            // Cuerpo de agua
            Assets.FillRect(sb, x0, y, viewW, Math.Max(0, cam.Y + viewH - y + 400), body);

            // Cresta de olas (franjas con onda senoidal)
            Color crest = front ? WaterLight : new Color(WaterLight.R, WaterLight.G, WaterLight.B, (byte)255);
            for (float x = (float)Math.Floor(x0 / 8f) * 8f; x < x1; x += 8f)
            {
                float wave = (float)Math.Sin(x * 0.03f + phase * (front ? -1.3f : 1f)) * 5f;
                Assets.FillRect(sb, x, y - 8 + wave, 8, 10, crest);
            }
        }
    }
}
