using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace WormsMonoGame
{
    /// <summary>Port de Team.ts (sin la parte de red).</summary>
    public class Team
    {
        public static int TeamCount;
        private static readonly string[] Colors = { "#FA6C1D", "#12AB00", "#B46DD2", "#B31A35", "#23A3C6", "#9A4C44" };

        public readonly List<Worm> Worms = new List<Worm>();
        public readonly WeaponManager WeaponManager = new WeaponManager();
        public readonly Color Color;
        public readonly string Name;
        public readonly int InitialNumberOfWorms = Settings.WormsPerTeam;
        private int currentWorm;
        private readonly GameSession game;

        public Team(GameSession game)
        {
            this.game = game;
            Color = Utilities.ParseHexColor(Utilities.PickUnique(Colors, "colors"));
            Name = "Team " + TeamCount;
            TeamCount++;

            for (int i = 0; i < InitialNumberOfWorms; i++)
            {
                Vector2 spawn = Utilities.PickUnique(game.Map.SpawnPoints, "spawnPoints");
                Worms.Add(new Worm(game, this, spawn.X, spawn.Y));
            }
        }

        public float GetPercentageHealth()
        {
            float total = 0;
            for (int i = 0; i < Worms.Count; i++) total += Worms[i].Health;
            return total / InitialNumberOfWorms;
        }

        public bool AreAllWormsDead()
        {
            for (int i = 0; i < Worms.Count; i++) if (!Worms[i].IsDead) return false;
            return true;
        }

        public Worm GetCurrentWorm() { return Worms[currentWorm]; }

        public void NextWorm()
        {
            for (int guard = 0; guard < Worms.Count; guard++)
            {
                currentWorm = (currentWorm + 1) % Worms.Count;
                if (!Worms[currentWorm].IsDead)
                {
                    Worms[currentWorm].ActivateWorm();
                    return;
                }
            }
        }

        public void Celebrate()
        {
            game.Camera.PanToPosition(Worms[0].PositionPx);
            Assets.GetSound("victory").Play();
        }

        public void Update()
        {
            for (int i = 0; i < Worms.Count; i++) Worms[i].Update();
        }

        public void Draw(Microsoft.Xna.Framework.Graphics.SpriteBatch sb)
        {
            for (int i = 0; i < Worms.Count; i++) Worms[i].Draw(sb);
        }
    }
}
