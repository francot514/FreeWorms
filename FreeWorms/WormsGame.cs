using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace WormsMonoGame
{
    /// <summary>
    /// Ventana principal MonoGame. Solo arranca el ScreenManager con el fondo y el menu principal;
    /// la partida vive en GameplayScreen (equivale a main.ts + el bucle de Game.ts).
    /// </summary>
    public class WormsGame : Microsoft.Xna.Framework.Game
    {
        private readonly GraphicsDeviceManager graphics;
        private ScreenManager screenManager;

        public WormsGame()
        {
            Settings.Load();   // configuracion guardada (video, audio, partida)

            graphics = new GraphicsDeviceManager(this);
            Window.Title = "Worms - MonoGame";

            // Modo de pantalla y tamano segun la configuracion, adaptados al escritorio del monitor
            VideoManager.Initialize(graphics, Window);
            VideoManager.Apply(false);
            IsMouseVisible = true;
            Content.RootDirectory = "Content";

            // Paso fijo a 60 Hz: la fisica y la logica van sincronizadas (como setInterval/step del original)
            IsFixedTimeStep = true;
            TargetElapsedTime = TimeSpan.FromSeconds(1.0 / 60.0);
        }

        protected override void LoadContent()
        {
            Assets.Init(GraphicsDevice);
            Assets.PreloadAll();
            Settings.ApplyAudio();
            VideoManager.PositionWindow();   // centra la ventana en el escritorio

            screenManager = new ScreenManager(this);
            screenManager.AddScreen(new BackgroundScreen());
            screenManager.AddScreen(new MainMenuScreen());
        }

        protected override void Update(GameTime gameTime)
        {
            Clock.Update(gameTime);
            Input.Update();

            if (Input.IsPressed(Keys.M)) Settings.Sound = !Settings.Sound;

            screenManager.Update(gameTime);
            base.Update(gameTime);
        }

        protected override void OnExiting(object sender, EventArgs args)
        {
            Settings.Save();
            base.OnExiting(sender, args);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Black);
            screenManager.Draw(gameTime);
            base.Draw(gameTime);
        }
    }

}
