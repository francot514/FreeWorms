using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace WormsMonoGame
{
    /// <summary>
    /// Gestiona la pila de pantallas: las actualiza, les reparte la entrada y las dibuja.
    /// A diferencia del ejemplo original NO es un DrawableGameComponent: WormsGame lo crea en
    /// LoadContent (cuando Assets ya esta inicializado) y llama a Update/Draw explicitamente.
    /// </summary>
    public class ScreenManager
    {
        private readonly List<GameScreen> screens = new List<GameScreen>();
        private readonly List<GameScreen> screensToUpdate = new List<GameScreen>();
        private readonly InputState input = new InputState();

        /// <summary>Escala de la interfaz (opcion de video). Los menus se dibujan en un espacio "virtual"
        /// de ViewWidth x ViewHeight que se amplia con UiMatrix al tamano real de la ventana.</summary>
        public float UiScale { get; private set; }
        public Matrix UiMatrix { get; private set; }
        public int ViewWidth { get; private set; }
        public int ViewHeight { get; private set; }

        public Microsoft.Xna.Framework.Game Game { get; private set; }
        public GraphicsDevice GraphicsDevice { get { return Game.GraphicsDevice; } }
        public SpriteBatch SpriteBatch { get; private set; }

        public ScreenManager(Microsoft.Xna.Framework.Game game)
        {
            Game = game;
            SpriteBatch = new SpriteBatch(game.GraphicsDevice);
            RefreshUi();
        }

        /// <summary>Recalcula la escala segun la ventana actual y la opcion elegida.</summary>
        public void RefreshUi()
        {
            Viewport vp = GraphicsDevice.Viewport;
            UiScale = Settings.ResolveUiScale(vp.Width, vp.Height);
            UiMatrix = Matrix.CreateScale(UiScale, UiScale, 1f);
            ViewWidth = Math.Max(1, (int)Math.Round(vp.Width / UiScale));
            ViewHeight = Math.Max(1, (int)Math.Round(vp.Height / UiScale));
        }

        /// <summary>True si hay otro MenuScreen por encima (evita dibujar dos menus superpuestos).</summary>
        public bool IsCoveredByAnotherMenu(GameScreen screen)
        {
            int index = screens.IndexOf(screen);
            for (int i = index + 1; i >= 0 && i < screens.Count; i++)
                if (screens[i] is MenuScreen) return true;
            return false;
        }

        public void Update(GameTime gameTime)
        {
            input.Update();
            RefreshUi();

            // Copia de la lista: las pantallas pueden anadirse/quitarse durante Update
            screensToUpdate.Clear();
            for (int i = 0; i < screens.Count; i++) screensToUpdate.Add(screens[i]);

            bool otherScreenHasFocus = !Game.IsActive;
            bool coveredByOtherScreen = false;

            while (screensToUpdate.Count > 0)
            {
                GameScreen screen = screensToUpdate[screensToUpdate.Count - 1];
                screensToUpdate.RemoveAt(screensToUpdate.Count - 1);

                screen.Update(gameTime, otherScreenHasFocus, coveredByOtherScreen);

                if (screen.ScreenState == ScreenState.TransitionOn || screen.ScreenState == ScreenState.Active)
                {
                    // Solo la primera pantalla activa de la pila recibe el input
                    if (!otherScreenHasFocus)
                    {
                        screen.HandleInput(input);
                        otherScreenHasFocus = true;
                    }
                    if (!screen.IsPopup) coveredByOtherScreen = true;
                }
            }
        }

        public void Draw(GameTime gameTime)
        {
            for (int i = 0; i < screens.Count; i++)
            {
                if (screens[i].ScreenState == ScreenState.Hidden) continue;
                screens[i].Draw(gameTime);
            }
        }

        public void AddScreen(GameScreen screen)
        {
            screen.ScreenManager = this;
            screen.IsExiting = false;
            screen.LoadContent();
            screens.Add(screen);
        }

        public void RemoveScreen(GameScreen screen)
        {
            screen.UnloadContent();
            screens.Remove(screen);
            screensToUpdate.Remove(screen);
        }

        public GameScreen[] GetScreens() { return screens.ToArray(); }

        /// <summary>Oscurece todo lo dibujado hasta ahora (alpha 0..1).</summary>
        public void FadeBackBufferToBlack(float alpha)
        {
            Viewport vp = GraphicsDevice.Viewport;
            SpriteBatch.Begin();
            SpriteBatch.Draw(Assets.Pixel, new Rectangle(0, 0, vp.Width, vp.Height), Color.Black * MathHelper.Clamp(alpha, 0f, 1f));
            SpriteBatch.End();
        }
    }
}
