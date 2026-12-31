using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace WormsMonoGame
{
    /// <summary>Pantalla de la partida: envuelve a GameSession (el Game.ts original).</summary>
    public class GameplayScreen : GameScreen
    {
        private GameSession session;
        private float pauseAlpha;
        private bool wasActive;

        public GameplayScreen()
        {
            TransitionOnTime = TimeSpan.FromSeconds(0.8);
            TransitionOffTime = TimeSpan.FromSeconds(0.5);
        }

        public override void LoadContent()
        {
            Viewport vp = ScreenManager.GraphicsDevice.Viewport;
            session = new GameSession(ScreenManager.GraphicsDevice, Settings.SelectedMap, vp.Width, vp.Height);

            // La carga tarda: evita que el bucle de tiempo fijo intente "recuperar" ese tiempo
            ScreenManager.Game.ResetElapsedTime();
        }

        public override void UnloadContent()
        {
            if (session != null && session.Terrain != null) session.Terrain.Dispose();
        }

        public override void Update(GameTime gameTime, bool otherScreenHasFocus, bool coveredByOtherScreen)
        {
            base.Update(gameTime, otherScreenHasFocus, coveredByOtherScreen);

            // Oscurece la partida gradualmente mientras otra pantalla la tapa (como en el ejemplo original)
            if (coveredByOtherScreen) pauseAlpha = Math.Min(pauseAlpha + 1f / 32f, 1f);
            else pauseAlpha = Math.Max(pauseAlpha - 1f / 32f, 0f);

            if (IsActive)
            {
                if (!wasActive)
                {
                    // Al volver de un menu seguimos con ENTER pulsado: no debe contar como "cargar disparo"
                    Input.Suppress(Keys.Enter);
                    Input.Suppress(Keys.Space);
                }
                Viewport vp = ScreenManager.GraphicsDevice.Viewport;
                session.Camera.Resize(vp.Width, vp.Height);
                session.Step();     // fisica a 60 Hz
                session.Update();   // logica
            }
            wasActive = IsActive;
        }

        public override void HandleInput(InputState input)
        {
            if (input.IsPauseGame())
                ScreenManager.AddScreen(new PauseMenuScreen());
        }

        public override void Draw(GameTime gameTime)
        {
            Viewport vp = ScreenManager.GraphicsDevice.Viewport;
            session.Draw(ScreenManager.SpriteBatch, ScreenManager.GraphicsDevice, vp.Width, vp.Height,
                ScreenManager.UiMatrix, ScreenManager.ViewWidth, ScreenManager.ViewHeight);

            if (TransitionPosition > 0 || pauseAlpha > 0)
            {
                float alpha = MathHelper.Lerp(1f - TransitionAlpha, 1f, pauseAlpha / 2f);
                ScreenManager.FadeBackBufferToBlack(alpha);
            }
        }
    }
}
