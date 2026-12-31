using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Microsoft.Xna.Framework.Audio;

namespace WormsMonoGame
{
    /// <summary>
    /// Port de Settings.ts mas las opciones configurables desde el menu. Los valores se guardan en
    /// %AppData%\WormsMonoGame\config.ini (Load/Save). Se quitaron los ajustes de red.
    /// </summary>
    public static class Settings
    {
        public const int TurnTimeWarning = 5;
        public const float WorldScale = 30f;   // pixeles por metro
        public static bool PhysicsDebugMode = false;

        // ---- Video ----
        public const int ModeWindowed = 0, ModeFullscreen = 1, ModeBorderless = 2;
        public static int DisplayMode = ModeWindowed;
        public static int ResWidth = 0, ResHeight = 0;     // 0 x 0 = AUTO (adaptar a la pantalla)
        public static bool VSync = true;
        public static int UiScaleIndex = 0;                // 0 = AUTO
        public static readonly float[] UiScales = { 0f, 0.75f, 1f, 1.25f, 1.5f, 2f, 2.5f, 3f };

        // ---- Audio ----
        public static bool Sound = true;
        public static int MasterVolume = 100;              // 0..100

        // ---- Partida ----
        public static readonly int[] TurnTimes = { 15, 30, 45, 60, 90 };
        public static int TurnTimeSeconds = 45;
        public static int WormsPerTeam = 4;
        public static bool ShowHelp = true;
        public static MapDef SelectedMap = Maps.Priates;
        public static int TeamCount = 2;

        public static float PlayerTurnTimeMs { get { return TurnTimeSeconds * 1000f; } }

        // ---------------------------------------------------------------- escala de interfaz
        /// <summary>Escala efectiva de la interfaz para un tamano de ventana (1.0 = disenada para 1280x720).</summary>
        public static float ResolveUiScale(int width, int height)
        {
            float s = UiScales[Math.Max(0, Math.Min(UiScaleIndex, UiScales.Length - 1))];
            if (s > 0) return s;
            s = Math.Min(width / 1280f, height / 720f);
            s = (float)Math.Round(s * 4f) / 4f;            // pasos de 0.25
            return Math.Max(0.75f, Math.Min(3f, s));
        }

        public static string UiScaleName(int index)
        {
            return index == 0 ? "AUTO" : ((int)Math.Round(UiScales[index] * 100)) + "%";
        }

        // ---------------------------------------------------------------- mapas / equipos
        /// <summary>Mapas cuya imagen existe realmente en data/images/levels.</summary>
        public static List<MapDef> AvailableMaps()
        {
            List<MapDef> result = new List<MapDef>();
            for (int i = 0; i < Maps.All.Length; i++)
            {
                if (Assets.FileExists("data/images/levels/" + Maps.All[i].TerrainImage + ".png"))
                    result.Add(Maps.All[i]);
            }
            return result;
        }

        /// <summary>Si el mapa elegido no existe, selecciona el primero disponible. False si no hay ninguno.</summary>
        public static bool EnsureSelectedMapAvailable()
        {
            List<MapDef> available = AvailableMaps();
            if (available.Count == 0) return false;
            if (!available.Contains(SelectedMap)) SelectedMap = available[0];
            ClampTeamCount();
            return true;
        }

        // Cada gusano necesita un punto de aparicion distinto
        public static int MaxTeams()
        {
            return Math.Min(4, Math.Max(2, SelectedMap.SpawnPoints.Length / Math.Max(1, WormsPerTeam)));
        }

        public static void ClampTeamCount()
        {
            if (TeamCount > MaxTeams()) TeamCount = MaxTeams();
            if (TeamCount < 2) TeamCount = 2;
        }

        // ---------------------------------------------------------------- audio
        public static void ApplyAudio()
        {
            try { SoundEffect.MasterVolume = MasterVolume / 100f; }
            catch (Exception e) { Console.WriteLine("No se pudo ajustar el volumen: " + e.Message); }
        }

        // ---------------------------------------------------------------- persistencia
        public static string ConfigPath
        {
            get
            {
                return Path.Combine(Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "WormsMonoGame"), "config.ini");
            }
        }

        public static void Save()
        {
            try
            {
                string dir = Path.GetDirectoryName(ConfigPath);
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);

                StringBuilder sb = new StringBuilder();
                sb.AppendLine("; Configuracion de WormsMonoGame (se regenera al cambiar opciones)");
                sb.AppendLine("DisplayMode=" + DisplayMode);
                sb.AppendLine("ResWidth=" + ResWidth);
                sb.AppendLine("ResHeight=" + ResHeight);
                sb.AppendLine("VSync=" + (VSync ? 1 : 0));
                sb.AppendLine("UiScale=" + UiScaleIndex);
                sb.AppendLine("Sound=" + (Sound ? 1 : 0));
                sb.AppendLine("Volume=" + MasterVolume);
                sb.AppendLine("TurnTime=" + TurnTimeSeconds);
                sb.AppendLine("WormsPerTeam=" + WormsPerTeam);
                sb.AppendLine("Teams=" + TeamCount);
                sb.AppendLine("ShowHelp=" + (ShowHelp ? 1 : 0));
                sb.AppendLine("Map=" + SelectedMap.Name);
                File.WriteAllText(ConfigPath, sb.ToString());
            }
            catch (Exception e)
            {
                Console.WriteLine("No se pudo guardar la configuracion: " + e.Message);
            }
        }

        public static void Load()
        {
            try
            {
                if (!File.Exists(ConfigPath)) return;
                foreach (string raw in File.ReadAllLines(ConfigPath))
                {
                    string line = raw.Trim();
                    if (line.Length == 0 || line[0] == ';' || line[0] == '#') continue;
                    int eq = line.IndexOf('=');
                    if (eq <= 0) continue;
                    string key = line.Substring(0, eq).Trim().ToLowerInvariant();
                    string val = line.Substring(eq + 1).Trim();
                    int n;
                    bool isInt = int.TryParse(val, NumberStyles.Integer, CultureInfo.InvariantCulture, out n);

                    switch (key)
                    {
                        case "displaymode": if (isInt) DisplayMode = n; break;
                        case "reswidth": if (isInt) ResWidth = n; break;
                        case "resheight": if (isInt) ResHeight = n; break;
                        case "vsync": if (isInt) VSync = n != 0; break;
                        case "uiscale": if (isInt) UiScaleIndex = n; break;
                        case "sound": if (isInt) Sound = n != 0; break;
                        case "volume": if (isInt) MasterVolume = n; break;
                        case "turntime": if (isInt) TurnTimeSeconds = n; break;
                        case "wormsperteam": if (isInt) WormsPerTeam = n; break;
                        case "teams": if (isInt) TeamCount = n; break;
                        case "showhelp": if (isInt) ShowHelp = n != 0; break;
                        case "map":
                            for (int i = 0; i < Maps.All.Length; i++)
                                if (string.Equals(Maps.All[i].Name, val, StringComparison.OrdinalIgnoreCase)) SelectedMap = Maps.All[i];
                            break;
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Configuracion ilegible, se usan valores por defecto: " + e.Message);
            }
            Validate();
        }

        // Evita que un archivo editado a mano deje el juego en un estado imposible
        private static void Validate()
        {
            if (DisplayMode < 0 || DisplayMode > 2) DisplayMode = ModeWindowed;
            if (ResWidth < 640 || ResHeight < 360) { ResWidth = 0; ResHeight = 0; }
            if (ResWidth > 16384 || ResHeight > 16384) { ResWidth = 0; ResHeight = 0; }
            if (UiScaleIndex < 0 || UiScaleIndex >= UiScales.Length) UiScaleIndex = 0;
            MasterVolume = Math.Max(0, Math.Min(100, MasterVolume));
            if (Array.IndexOf(TurnTimes, TurnTimeSeconds) < 0) TurnTimeSeconds = 45;
            WormsPerTeam = Math.Max(1, Math.Min(4, WormsPerTeam));
            TeamCount = Math.Max(2, Math.Min(4, TeamCount));
            ClampTeamCount();
        }
    }
}
