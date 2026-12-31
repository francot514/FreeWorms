using System;

namespace WormsMonoGame
{
    /// <summary>Menu de opciones: reparte en Video, Audio y Juego.</summary>
    public class OptionsMenuScreen : MenuScreen
    {
        private readonly bool overGame;

        /// <param name="overGame">true si se abre desde la pausa (se dibuja sobre la partida).</param>
        public OptionsMenuScreen(bool overGame) : base("OPCIONES")
        {
            this.overGame = overGame;
            IsPopup = overGame;
            FirstEntryY = 0.40f;

            MenuEntry videoEntry = new MenuEntry("VIDEO");
            MenuEntry audioEntry = new MenuEntry("AUDIO");
            MenuEntry gameEntry = new MenuEntry("JUEGO");
            MenuEntry backEntry = new MenuEntry("VOLVER");

            videoEntry.Selected += delegate { ScreenManager.AddScreen(new VideoOptionsScreen(overGame)); };
            audioEntry.Selected += delegate { ScreenManager.AddScreen(new AudioOptionsScreen(overGame)); };
            gameEntry.Selected += delegate { ScreenManager.AddScreen(new GameOptionsScreen(overGame)); };
            backEntry.Selected += OnCancel;

            MenuEntries.Add(videoEntry);
            MenuEntries.Add(audioEntry);
            MenuEntries.Add(gameEntry);
            MenuEntries.Add(backEntry);
        }

        protected override void OnCancel()
        {
            Settings.Save();
            base.OnCancel();
        }
    }
}
