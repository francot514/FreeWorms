using System.Collections.Generic;

namespace WormsMonoGame
{
    /// <summary>Port de GameStateManager.ts: gestiona turnos y ganador.</summary>
    public class GameStateManager
    {
        private readonly GameSession game;
        private bool nextTurnTrigger;
        private int currentPlayerIndex;
        private List<Player> players;
        public bool IsStarted;
        public bool PhysicsWorldSettled;

        public GameStateManager(GameSession game) { this.game = game; }

        public void Init(List<Player> players)
        {
            this.players = players;
            IsStarted = true;
        }

        public void TriggerNextTurn()
        {
            game.MiscEffects.StopAll();
            nextTurnTrigger = true;
            if (game.WormManager != null) game.WormManager.DeactivateTurnEndWeapons();
        }

        public void TimerTriggerNextTurn()
        {
            game.WormManager.DeactivateAllNonTimeBasedWeapons();
            TriggerNextTurn();
        }

        public bool HasNextTurnBeenTriggered() { return nextTurnTrigger; }

        public bool ReadyForNextTurn()
        {
            if (nextTurnTrigger)
            {
                if (game.ParticleEffects.AreAllAnimationsFinished() && game.WormManager.AreAllWormsReadyForNextTurn())
                {
                    nextTurnTrigger = false;
                    return true;
                }
            }
            return false;
        }

        public Player GetCurrentPlayer() { return players[currentPlayerIndex]; }

        /// <summary>Pasa al siguiente jugador; devuelve false si su equipo ya esta eliminado.</summary>
        public bool NextPlayer()
        {
            nextTurnTrigger = false;
            currentPlayerIndex = (currentPlayerIndex + 1) % players.Count;
            Player p = GetCurrentPlayer();
            if (p.Team.GetPercentageHealth() <= 0) return false;

            p.Team.NextWorm();
            game.Camera.CancelPan();
            game.Camera.PanToPosition(p.Team.GetCurrentWorm().PositionPx);
            return true;
        }

        public Player CheckForWinner()
        {
            Player alive = null;
            int count = 0;
            for (int i = players.Count - 1; i >= 0; i--)
            {
                if (!players[i].Team.AreAllWormsDead()) { alive = players[i]; count++; }
            }
            return count == 1 ? alive : null;
        }
    }
}
