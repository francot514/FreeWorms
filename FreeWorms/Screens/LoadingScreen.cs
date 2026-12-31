using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace WormsMonoGame
{
    /// <summary>
    /// Pantalla intermedia: hace salir a todas las demas, muestra "CARGANDO" (si la carga es lenta)
    /// y solo entonces anade las nuevas pantallas, de modo que la carga pesada (crear el terreno)
    /// ocurre con el mensaje ya dibujado.
    /// </summary>
    public class LoadingScreen : GameScreen
    {
        private readonly bool loadingIsSlow;
        private bool otherScreensAreGone;
        private readonly GameScreen[] screensToLoad;

        private LoadingScreen(ScreenManager screenManager, bool loadingIsSlow, GameScreen[] screensToLoad)
        {
            this.loadingIsSlow = loadingIsSlow;
            this.screensToLoad = screensToLoad;
            TransitionOnTime = TimeSpan.FromSeconds(0.5);
        }

        public static void Load(ScreenManager screenManager, bool loadingIsSlow, params GameScreen[] screensToLoad)
        {
            foreach (GameScreen screen in screenManager.GetScreens()) screen.ExitScreen();
            screenManager.AddScreen(new LoadingScreen(screenManager, loadingIsSlow, screensToLoad));
        }

        public override void Update(GameTime gameTime, bool otherScreenHasFocus, bool coveredByOtherScreen)
        {
            base.Update(gameTime, otherScreenHasFocus, coveredByOtherScreen);

            if (otherScreensAreGone)
            {
                ScreenManager.RemoveScreen(this);
                foreach (GameScreen screen in screensToLoad)
                    if (screen != null) ScreenManager.AddScreen(screen);

                // La carga pudo tardar: evita que el juego "salte" para recuperar el tiempo perdido
                ScreenManager.Game.ResetElapsedTime();
            }
        }

        public override void Draw(GameTime gameTime)
        {
            // Cuando solo queda esta pantalla, las demas ya salieron del todo
            if (ScreenState == ScreenState.Active && ScreenManager.GetScreens().Length == 1)
                otherScreensAreGone = true;

            if (loadingIsSlow)
            {
                SpriteBatch sb = ScreenManager.SpriteBatch;
                                int dots = (int)(gameTime.TotalGameTime.TotalSeconds * 3) % 4;
                string text = "CARGANDO" + new string('.', dots);
                sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp, null, null, null, ScreenManager.UiMatrix);
                PixelFont.Draw(sb, text, new Vector2(ScreenManager.ViewWidth / 2f - PixelFont.Measure("CARGANDO...", 5) / 2f, ScreenManager.ViewHeight / 2f - 17),
                    Color.White * TransitionAlpha, 5);
                sb.End();
            }
        }
    }
}
