using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace WormsMonoGame
{
    /// <summary>Port de Game.ts (modo LOCAL_GAME). Une terreno, fisica, jugadores, camara y efectos.</summary>
    public class GameSession
    {
        public static int PlayerCount { get { return Settings.TeamCount; } }

        public readonly MapDef Map;
        public Terrain Terrain;
        public Camera Camera;
        public GameStateManager State;
        public WormManager WormManager;
        public readonly List<Player> Players = new List<Player>();
        public EffectsManager ParticleEffects = new EffectsManager();
        public EffectsManager MiscEffects = new EffectsManager();
        public EffectsManager EnvironmentEffects = new EffectsManager();
        public readonly List<PlacedMine> Mines = new List<PlacedMine>();
        public Hud Hud;
        public Player Winner;
        public bool GameOver { get { return Winner != null; } }

        private GameTimer turnTimer;
        private int previousSecond = -1;
        private double settleMs;

        public GameSession(GraphicsDevice device, MapDef map, int viewW, int viewH)
        {
            Map = map;
            Team.TeamCount = 0;
            Utilities.ResetPickUnique();
            Worm.AttentionSemaphore = 0;

            Physics.Init();
            State = new GameStateManager(this);
            Hud = new Hud();

            Texture2D terrainImage = Assets.GetTexture("data/images/levels/" + map.TerrainImage + ".png");
            if (terrainImage == null)
                throw new System.IO.FileNotFoundException("Falta data/images/levels/" + map.TerrainImage + ".png junto al ejecutable.");

            Terrain = new Terrain(device, terrainImage);
            Camera = new Camera(Terrain.WorldWidth, Terrain.WorldHeight, viewW, viewH);
            Camera.SetX(Terrain.WorldWidth / 2f);
            Camera.SetY(Terrain.WorldHeight / 2f);

            for (int i = 0; i < PlayerCount; i++) Players.Add(new Player(this, i + 1));
            State.Init(Players);
            WormManager = new WormManager(Players);

            turnTimer = new GameTimer(Settings.PlayerTurnTimeMs);
            for (int i = 0; i < 15; i++) EnvironmentEffects.Add(new Cloud(Terrain.WorldWidth, Terrain.SeaLevel));

            NextTurn();
        }

        public void NextTurn()
        {
            int guard = 0;
            while (!State.NextPlayer() && guard++ < Players.Count) { }
            turnTimer.Reset();
            previousSecond = -1;
            Assets.GetSound("turn_start").Play();
            Hud.Notify(State.GetCurrentPlayer().Team.Name + " - TU TURNO", 3500);
        }

        public void Update()
        {
            if (!State.IsStarted) return;

            // Igual que el setTimeout de 1200 ms del original
            if (!State.PhysicsWorldSettled)
            {
                settleMs += Clock.DeltaMs;
                if (settleMs > 1200) State.PhysicsWorldSettled = true;
            }

            if (Winner == null)
            {
                Winner = State.CheckForWinner();
                if (Winner != null)
                {
                    turnTimer.Pause();
                    Winner.Team.Celebrate();
                    Hud.Notify(Winner.Team.Name + " GANA!", 60000);
                }
            }

            if (State.ReadyForNextTurn() && Winner == null) NextTurn();

            for (int i = Players.Count - 1; i >= 0; i--) Players[i].Update();

            for (int i = Mines.Count - 1; i >= 0; i--)
            {
                Mines[i].Update();
                if (Mines[i].Removed) Mines.RemoveAt(i);
            }

            Terrain.Update();
            Camera.Update();
            ParticleEffects.Update();
            MiscEffects.Update();
            EnvironmentEffects.Update();
            UpdateTurnTimer();
            Hud.Update();
        }

        private void UpdateTurnTimer()
        {
            turnTimer.Update();
            int timeLeft = (int)System.Math.Floor(turnTimer.GetTimeLeft() / 1000.0);
            if (timeLeft != previousSecond && timeLeft >= 0)
            {
                if (timeLeft == 5) Assets.GetSound("hurry").Play();
                if (timeLeft < Settings.TurnTimeWarning) Assets.GetSound("timer_tick").Play(0.3f);
                previousSecond = timeLeft;
            }
            if (turnTimer.HasTimePeriodPassed(false))
            {
                turnTimer.Pause();
                State.TimerTriggerNextTurn();
            }
        }

        public int SecondsLeft { get { return System.Math.Max(0, (int)System.Math.Floor(turnTimer.GetTimeLeft() / 1000.0)); } }

        /// <summary>Un paso de fisica a 60 Hz (Game.step).</summary>
        public void Step()
        {
            if (State.IsStarted) Physics.Step(1f / 60f);
        }

        public void Draw(SpriteBatch sb, GraphicsDevice device, int viewW, int viewH, Matrix uiMatrix, int uiW, int uiH)
        {
            device.Clear(new Color(135, 190, 235));

            // Mundo (con matriz de camara)
            sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, null, null, null, Camera.Transform);
            EnvironmentEffects.Draw(sb);
            Terrain.DrawBackground(sb, Camera, viewW, viewH);
            Terrain.Draw(sb);
            for (int i = 0; i < Mines.Count; i++) Mines[i].Draw(sb);
            for (int i = Players.Count - 1; i >= 0; i--) Players[i].Draw(sb);
            MiscEffects.Draw(sb);
            ParticleEffects.Draw(sb);
            Terrain.DrawForeground(sb, Camera, viewW, viewH);
            sb.End();

            // Interfaz (sin camara)
            sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp, null, null, null, uiMatrix);
            Hud.Draw(sb, this, uiW, uiH);
            sb.End();
        }
    }
}
