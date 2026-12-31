using System;
using Microsoft.Xna.Framework;

namespace WormsMonoGame
{
    /// <summary>Menu principal: Jugar, Opciones, Controles y Salir.</summary>
    public class MainMenuScreen : MenuScreen
    {
        public MainMenuScreen() : base("WORMS")
        {
            TitleScale = 10;
            MenuSubtitle = "CLON HTML5 - VERSION MONOGAME";
            FirstEntryY = 0.46f;

            MenuEntry playEntry = new MenuEntry("JUGAR");
            MenuEntry optionsEntry = new MenuEntry("OPCIONES");
            MenuEntry controlsEntry = new MenuEntry("CONTROLES");
            MenuEntry exitEntry = new MenuEntry("SALIR");

            playEntry.Selected += PlayMenuEntrySelected;
            optionsEntry.Selected += OptionsMenuEntrySelected;
            controlsEntry.Selected += ControlsMenuEntrySelected;
            exitEntry.Selected += OnCancel;

            MenuEntries.Add(playEntry);
            MenuEntries.Add(optionsEntry);
            MenuEntries.Add(controlsEntry);
            MenuEntries.Add(exitEntry);
        }

        private void PlayMenuEntrySelected(object sender, EventArgs e)
        {
            if (!Settings.EnsureSelectedMapAvailable())
            {
                ScreenManager.AddScreen(new MessageBoxScreen(
                    "NO SE ENCONTRO NINGUN MAPA\nCOLOCA LAS IMAGENES EN DATA/IMAGES/LEVELS", false));
                return;
            }
            // La creacion del terreno es pesada: se muestra "CARGANDO"
            LoadingScreen.Load(ScreenManager, true, new GameplayScreen());
        }

        private void OptionsMenuEntrySelected(object sender, EventArgs e)
        {
            ScreenManager.AddScreen(new OptionsMenuScreen(false));
        }

        private void ControlsMenuEntrySelected(object sender, EventArgs e)
        {
            ScreenManager.AddScreen(new ControlsScreen());
        }

        // Escape o "Salir": pide confirmacion
        protected override void OnCancel()
        {
            MessageBoxScreen confirm = new MessageBoxScreen("SEGURO QUE QUIERES SALIR?");
            confirm.Accepted += delegate { ScreenManager.Game.Exit(); };
            ScreenManager.AddScreen(confirm);
        }
    }
}
