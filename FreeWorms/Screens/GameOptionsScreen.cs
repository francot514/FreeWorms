using System;
using System.Collections.Generic;

namespace WormsMonoGame
{
    /// <summary>Opciones de partida: mapa, equipos, gusanos por equipo, tiempo de turno y ayuda en pantalla.</summary>
    public class GameOptionsScreen : MenuScreen
    {
        private readonly List<MapDef> maps;
        private readonly OptionEntry mapEntry, teamsEntry, wormsEntry, turnEntry, helpEntry;

        public GameOptionsScreen(bool overGame) : base("JUEGO")
        {
            IsPopup = overGame;
            FirstEntryY = 0.34f;
            MenuSubtitle = overGame ? "SE APLICA A LA SIGUIENTE PARTIDA" : null;
            FooterHint = "IZQ/DER: CAMBIAR    ENTER: SIGUIENTE    ESC: VOLVER";

            Settings.EnsureSelectedMapAvailable();
            maps = Settings.AvailableMaps();

            string[] mapNames = new string[Math.Max(1, maps.Count)];
            for (int i = 0; i < mapNames.Length; i++)
                mapNames[i] = maps.Count > 0 ? maps[i].Name.ToUpperInvariant() : "NINGUNO";

            string[] turnNames = new string[Settings.TurnTimes.Length];
            for (int i = 0; i < turnNames.Length; i++) turnNames[i] = Settings.TurnTimes[i] + " S";

            mapEntry = new OptionEntry("MAPA", mapNames, Math.Max(0, maps.IndexOf(Settings.SelectedMap)));
            teamsEntry = new OptionEntry("EQUIPOS", TeamValues(), Settings.TeamCount - 2);
            wormsEntry = new OptionEntry("GUSANOS POR EQUIPO", new string[] { "1", "2", "3", "4" }, Settings.WormsPerTeam - 1);
            turnEntry = new OptionEntry("TIEMPO DE TURNO", turnNames, Math.Max(0, Array.IndexOf(Settings.TurnTimes, Settings.TurnTimeSeconds)));
            helpEntry = new OptionEntry("AYUDA EN PANTALLA", new string[] { "NO", "SI" }, Settings.ShowHelp ? 1 : 0);
            MenuEntry backEntry = new MenuEntry("VOLVER");

            mapEntry.Changed += delegate
            {
                if (maps.Count > 0) Settings.SelectedMap = maps[mapEntry.Index];
                RefreshTeams();
                Settings.Save();
            };
            teamsEntry.Changed += delegate { Settings.TeamCount = teamsEntry.Index + 2; Settings.Save(); };
            wormsEntry.Changed += delegate
            {
                Settings.WormsPerTeam = wormsEntry.Index + 1;
                RefreshTeams();     // hay menos equipos posibles si cada uno necesita mas puntos de aparicion
                Settings.Save();
            };
            turnEntry.Changed += delegate { Settings.TurnTimeSeconds = Settings.TurnTimes[turnEntry.Index]; Settings.Save(); };
            helpEntry.Changed += delegate { Settings.ShowHelp = helpEntry.Index == 1; Settings.Save(); };
            backEntry.Selected += OnCancel;

            MenuEntries.Add(mapEntry);
            MenuEntries.Add(teamsEntry);
            MenuEntries.Add(wormsEntry);
            MenuEntries.Add(turnEntry);
            MenuEntries.Add(helpEntry);
            MenuEntries.Add(backEntry);
        }

        private static string[] TeamValues()
        {
            int max = Settings.MaxTeams();
            string[] v = new string[max - 1];
            for (int i = 0; i < v.Length; i++) v[i] = (i + 2).ToString();
            return v;
        }

        // El numero maximo de equipos depende del mapa y de los gusanos por equipo
        private void RefreshTeams()
        {
            Settings.ClampTeamCount();
            teamsEntry.SetValues(TeamValues(), Settings.TeamCount - 2);
        }
    }
}
