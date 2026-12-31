using System.Collections.Generic;

namespace WormsMonoGame
{
    /// <summary>Port de WormManager.ts.</summary>
    public class WormManager
    {
        public readonly List<Worm> AllWorms = new List<Worm>();

        public WormManager(List<Player> players)
        {
            for (int i = 0; i < players.Count; i++)
                AllWorms.AddRange(players[i].Team.Worms);
        }

        public bool AreAllWormsReadyForNextTurn()
        {
            return Worm.AttentionSemaphore == 0 && AreAllWormsStationary()
                && AreAllWormsDamageTaken() && AreAllWeaponsDeactivated();
        }

        public bool AreAllWormsStationary()
        {
            for (int i = AllWorms.Count - 1; i >= 0; i--)
                if (!AllWorms[i].IsStationary()) return false;
            return true;
        }

        public Worm FindFastestMovingWorm()
        {
            float highest = 0;
            Worm fastest = null;
            for (int i = AllWorms.Count - 1; i >= 0; i--)
            {
                float len = AllWorms[i].Body.LinearVelocity.Length();
                if (len > highest) { highest = len; fastest = AllWorms[i]; }
            }
            return fastest;
        }

        public bool AreAllWeaponsDeactivated()
        {
            for (int i = AllWorms.Count - 1; i >= 0; i--)
                if (AllWorms[i].Team.WeaponManager.GetCurrentWeapon().IsActive) return false;
            return true;
        }

        // Al agotarse el tiempo se desactivan las armas que no dependen de un temporizador propio.
        public void DeactivateAllNonTimeBasedWeapons()
        {
            for (int i = AllWorms.Count - 1; i >= 0; i--)
            {
                BaseWeapon w = AllWorms[i].Team.WeaponManager.GetCurrentWeapon();
                if (w.IsActive && !(w is ThrowableWeapon || w is ProjectileWeapon))
                    w.Deactivate();
            }
        }

        // Jetpack, cuerda, taladro y soplete no terminan el turno por si solos: se sueltan al acabar
        public void DeactivateTurnEndWeapons()
        {
            for (int i = AllWorms.Count - 1; i >= 0; i--)
            {
                BaseWeapon w = AllWorms[i].Team.WeaponManager.GetCurrentWeapon();
                if (w.IsActive && w.DeactivateOnTurnEnd) w.Deactivate();
            }
        }

        public bool AreAllWormsDamageTaken()
        {
            for (int i = 0; i < AllWorms.Count; i++)
            {
                Worm w = AllWorms[i];
                if (w.DamageTake != 0) return false;
                if (w.Health <= 0 && w.DamageTake == 0 && !w.IsDead) return false;
            }
            return true;
        }
    }
}
