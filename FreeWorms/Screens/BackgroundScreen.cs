using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace WormsMonoGame
{
    /// <summary>
    /// Fondo animado de los menus (cielo en degradado, nubes y mar), generado por codigo.
    /// Permanece siempre en la parte inferior de la pila.
    /// </summary>
    public class BackgroundScreen : GameScreen
    {
        private readonly EffectsManager clouds = new EffectsManager();
        private readonly Waves waves = new Waves();
        private Camera camera;
        private int lastWidth, lastHeight;

        public BackgroundScreen()
        {
            TransitionOnTime = TimeSpan.FromSeconds(0.5);
            TransitionOffTime = TimeSpan.FromSeconds(0.5);
        }

        public override void LoadContent() { Rebuild(); }

        // Ajusta camara y nubes al tamano actual de la ventana (cambio de resolucion / modo de pantalla)
        private void Rebuild()
        {
            Viewport vp = ScreenManager.GraphicsDevice.Viewport;
            lastWidth = vp.Width;
            lastHeight = vp.Height;
            camera = new Camera(vp.Width, vp.Height, vp.Width, vp.Height);
            clouds.StopAll();
            int count = Math.Max(6, vp.Width / 140);
            for (int i = 0; i < count; i++) clouds.Add(new Cloud(vp.Width, vp.Height * 1.2f));
        }

        // Nunca se considera "tapada": el fondo debe verse tras todos los menus
        public override void Update(GameTime gameTime, bool otherScreenHasFocus, bool coveredByOtherScreen)
        {
            base.Update(gameTime, otherScreenHasFocus, false);
            Viewport vp = ScreenManager.GraphicsDevice.Viewport;
            if (vp.Width != lastWidth || vp.Height != lastHeight) Rebuild();
            clouds.Update();
            waves.Update();
        }

        public override void Draw(GameTime gameTime)
        {
            SpriteBatch sb = ScreenManager.SpriteBatch;
            Viewport vp = ScreenManager.GraphicsDevice.Viewport;

            sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp);

            // Cielo en bandas
            Color top = new Color(52, 110, 190), bottom = new Color(160, 212, 244);
            const int band = 8;
            for (int y = 0; y < vp.Height; y += band)
                Assets.FillRect(sb, 0, y, vp.Width, band, Color.Lerp(top, bottom, y / (float)vp.Height));

            clouds.Draw(sb);

            float seaY = vp.Height * 0.84f;
            waves.DrawSea(sb, camera, vp.Width, vp.Height, seaY, vp.Width, false);
            waves.DrawSea(sb, camera, vp.Width, vp.Height, seaY, vp.Width, true);
            sb.End();

            // Fundido de entrada/salida del propio fondo
            ScreenManager.FadeBackBufferToBlack(1f - TransitionAlpha);
        }
    }
}
