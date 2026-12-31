using System;
using Microsoft.Xna.Framework;

namespace WormsMonoGame
{
    /// <summary>Menu emergente de pausa (se muestra sobre la partida).</summary>
    public class PauseMenuScreen : MenuScreen
    {
        public PauseMenuScreen() : base("PAUSA")
        {
            IsPopup = true;
            FirstEntryY = 0.38f;

            MenuEntry resumeEntry = new MenuEntry("CONTINUAR");
            MenuEntry restartEntry = new MenuEntry("REINICIAR PARTIDA");
            MenuEntry optionsEntry = new MenuEntry("OPCIONES");
            MenuEntry quitEntry = new MenuEntry("SALIR AL MENU PRINCIPAL");

            resumeEntry.Selected += OnCancel;
            restartEntry.Selected += RestartSelected;
            optionsEntry.Selected += delegate { ScreenManager.AddScreen(new OptionsMenuScreen(true)); };
            quitEntry.Selected += QuitSelected;

            MenuEntries.Add(resumeEntry);
            MenuEntries.Add(restartEntry);
            MenuEntries.Add(optionsEntry);
            MenuEntries.Add(quitEntry);
        }

        private void RestartSelected(object sender, EventArgs e)
        {
            MessageBoxScreen confirm = new MessageBoxScreen("REINICIAR LA PARTIDA?");
            confirm.Accepted += delegate { LoadingScreen.Load(ScreenManager, true, new GameplayScreen()); };
            ScreenManager.AddScreen(confirm);
        }

        private void QuitSelected(object sender, EventArgs e)
        {
            MessageBoxScreen confirm = new MessageBoxScreen("SALIR AL MENU PRINCIPAL?\nSE PERDERA LA PARTIDA");
            confirm.Accepted += delegate
            {
                LoadingScreen.Load(ScreenManager, false, new BackgroundScreen(), new MainMenuScreen());
            };
            ScreenManager.AddScreen(confirm);
        }
    }
}
