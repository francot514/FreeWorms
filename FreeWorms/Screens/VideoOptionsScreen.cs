using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace WormsMonoGame
{
    /// <summary>
    /// Opciones de video: modo de pantalla, resolucion, vsync y escala de la interfaz.
    /// Los cambios quedan "pendientes" hasta pulsar APLICAR; si cambia modo o resolucion se pide
    /// confirmacion y se revierte solo si no se confirma.
    /// </summary>
    public class VideoOptionsScreen : MenuScreen
    {
        private static readonly string[] ModeNames = { "VENTANA", "PANTALLA COMPLETA", "SIN BORDES" };

        private readonly OptionEntry modeEntry, resEntry, vsyncEntry, scaleEntry;
        private readonly MenuEntry applyEntry;

        // Valores pendientes (aun no aplicados)
        private int pMode;
        private Point pRes;
        private bool pVsync;
        private int pScale;
        private List<Point> resList;

        public VideoOptionsScreen(bool overGame) : base("VIDEO")
        {
            IsPopup = overGame;
            FirstEntryY = 0.32f;
            FooterHint = "IZQ/DER: CAMBIAR    ENTER: SIGUIENTE    ESC: VOLVER";

            LoadPending();

            modeEntry = new OptionEntry("PANTALLA", ModeNames, pMode);
            resEntry = new OptionEntry("RESOLUCION", new string[] { "AUTO" }, 0);
            vsyncEntry = new OptionEntry("VSYNC", new string[] { "NO", "SI" }, pVsync ? 1 : 0);

            string[] scaleNames = new string[Settings.UiScales.Length];
            for (int i = 0; i < scaleNames.Length; i++) scaleNames[i] = Settings.UiScaleName(i);
            scaleEntry = new OptionEntry("ESCALA DE INTERFAZ", scaleNames, pScale);

            applyEntry = new MenuEntry("APLICAR CAMBIOS");
            MenuEntry defaultsEntry = new MenuEntry("VALORES POR DEFECTO");
            MenuEntry backEntry = new MenuEntry("VOLVER");

            modeEntry.Changed += delegate
            {
                pMode = modeEntry.Index;
                // La resolucion elegida debe existir en el modo nuevo; si no, vuelve a AUTO
                if (!VideoManager.AvailableResolutions(pMode, Point.Zero).Contains(pRes)) pRes = Point.Zero;
                RebuildResolutionEntry();
                RefreshApplyText();
            };
            resEntry.Changed += delegate { pRes = resList[resEntry.Index]; RefreshApplyText(); };
            vsyncEntry.Changed += delegate { pVsync = vsyncEntry.Index == 1; RefreshApplyText(); };
            scaleEntry.Changed += delegate { pScale = scaleEntry.Index; RefreshApplyText(); };

            applyEntry.Selected += delegate { ApplyPending(); };
            defaultsEntry.Selected += delegate
            {
                pMode = Settings.ModeWindowed; pRes = Point.Zero; pVsync = true; pScale = 0;
                SyncEntries();
                ApplyPending();
            };
            backEntry.Selected += OnCancel;

            MenuEntries.Add(modeEntry);
            MenuEntries.Add(resEntry);
            MenuEntries.Add(vsyncEntry);
            MenuEntries.Add(scaleEntry);
            MenuEntries.Add(applyEntry);
            MenuEntries.Add(defaultsEntry);
            MenuEntries.Add(backEntry);

            SyncEntries();
        }

        private void LoadPending()
        {
            pMode = Settings.DisplayMode;
            pRes = new Point(Settings.ResWidth, Settings.ResHeight);
            pVsync = Settings.VSync;
            pScale = Settings.UiScaleIndex;
        }

        // Rellena la lista de resoluciones segun el modo, mostrando el tamano real que tendria AUTO
        private void RebuildResolutionEntry()
        {
            resList = VideoManager.AvailableResolutions(pMode, pRes);
            string[] names = new string[resList.Count];
            for (int i = 0; i < names.Length; i++)
            {
                Point p = resList[i];
                if (p == Point.Zero)
                {
                    Point real = VideoManager.ResolveSize(pMode, 0, 0);
                    names[i] = "AUTO (" + real.X + "X" + real.Y + ")";
                }
                else names[i] = p.X + "X" + p.Y;
            }
            int idx = resList.IndexOf(pRes);
            resEntry.SetValues(names, idx < 0 ? 0 : idx);
        }

        private void SyncEntries()
        {
            modeEntry.Index = pMode;
            vsyncEntry.Index = pVsync ? 1 : 0;
            scaleEntry.Index = pScale;
            RebuildResolutionEntry();
            RefreshApplyText();
        }

        private bool IsPending()
        {
            return pMode != Settings.DisplayMode || pRes.X != Settings.ResWidth || pRes.Y != Settings.ResHeight
                || pVsync != Settings.VSync || pScale != Settings.UiScaleIndex;
        }

        private void RefreshApplyText()
        {
            applyEntry.Text = IsPending() ? "APLICAR CAMBIOS (PENDIENTES)" : "APLICAR CAMBIOS";
        }

        private void ApplyPending()
        {
            if (!IsPending()) return;

            // Copia para poder revertir
            int oldMode = Settings.DisplayMode, oldW = Settings.ResWidth, oldH = Settings.ResHeight, oldScale = Settings.UiScaleIndex;
            bool oldVsync = Settings.VSync;

            Settings.DisplayMode = pMode;
            Settings.ResWidth = pRes.X;
            Settings.ResHeight = pRes.Y;
            Settings.VSync = pVsync;
            Settings.UiScaleIndex = pScale;

            Action restore = delegate
            {
                Settings.DisplayMode = oldMode; Settings.ResWidth = oldW; Settings.ResHeight = oldH;
                Settings.VSync = oldVsync; Settings.UiScaleIndex = oldScale;
                try { VideoManager.Apply(true); } catch (Exception e) { Console.WriteLine("Error al revertir video: " + e.Message); }
                ScreenManager.RefreshUi();
                LoadPending();
                SyncEntries();
            };

            try
            {
                VideoManager.Apply(true);
            }
            catch (Exception e)
            {
                // Modo no soportado por el equipo: vuelve a lo anterior y avisa
                Console.WriteLine("No se pudo aplicar el modo de video: " + e.Message);
                restore();
                ScreenManager.AddScreen(new MessageBoxScreen("NO SE PUDO APLICAR ESE MODO DE VIDEO", false));
                return;
            }

            ScreenManager.RefreshUi();
            bool needsConfirm = pMode != oldMode || pRes.X != oldW || pRes.Y != oldH;
            if (needsConfirm)
            {
                // Tras el cambio de ventana el menu puede haber cambiado de tamano: se rehacen los textos
                SyncEntries();
                ScreenManager.AddScreen(new VideoConfirmScreen(Settings.Save, restore));
            }
            else
            {
                Settings.Save();
                SyncEntries();
            }
        }

        protected override void OnCancel()
        {
            Settings.Save();
            base.OnCancel();
        }
    }
}
