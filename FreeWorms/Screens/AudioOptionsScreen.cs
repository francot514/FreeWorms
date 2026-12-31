using System;

namespace WormsMonoGame
{
    /// <summary>Opciones de audio: sonido activado y volumen general.</summary>
    public class AudioOptionsScreen : MenuScreen
    {
        private readonly OptionEntry soundEntry;
        private readonly OptionEntry volumeEntry;

        public AudioOptionsScreen(bool overGame) : base("AUDIO")
        {
            IsPopup = overGame;
            FirstEntryY = 0.40f;
            FooterHint = "IZQ/DER: CAMBIAR    ENTER: SIGUIENTE    ESC: VOLVER";

            string[] volumes = new string[11];
            for (int i = 0; i <= 10; i++) volumes[i] = (i * 10) + "%";

            soundEntry = new OptionEntry("SONIDO", new string[] { "NO", "SI" }, Settings.Sound ? 1 : 0);
            volumeEntry = new OptionEntry("VOLUMEN", volumes, Settings.MasterVolume / 10);
            MenuEntry backEntry = new MenuEntry("VOLVER");

            soundEntry.Changed += delegate
            {
                Settings.Sound = soundEntry.Index == 1;
                Settings.Save();
            };
            volumeEntry.Changed += delegate
            {
                Settings.MasterVolume = volumeEntry.Index * 10;
                Settings.ApplyAudio();
                Settings.Save();
                Assets.GetSound("menu_select").Play(1f);   // muestra del volumen elegido
            };
            backEntry.Selected += OnCancel;

            MenuEntries.Add(soundEntry);
            MenuEntries.Add(volumeEntry);
            MenuEntries.Add(backEntry);
        }
    }
}
