using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace WormsMonoGame
{
    /// <summary>
    /// Port de Minigun.ts: rafaga de 1 s que cada 300 ms dispara un rayo cuyo impacto es una pequena
    /// explosion (deforma el terreno y daña/empuja gusanos). Al terminar la rafaga acaba el turno.
    /// </summary>
    public class Minigun : RayWeapon
    {
        private readonly GameTimer fireRate = new GameTimer(300);
        private readonly GameTimer burst = new GameTimer(1000);

        public Minigun(int ammo) : base("Minigun", ammo)
        {
            damageToTerrainRadius = 30; // px
            damageToWorm = 30;
            forceScaler = 30;
            HeldSprite = new Sprite(Sprites.HeldMinigun);
            HeldOrigin = new Vector2(16, 11);
            HeldWhileActive = true;
        }

        public override bool BlocksWormControl { get { return IsActive; } }
        public override bool TriggerOnPress { get { return true; } }

        public override void Activate(Worm worm)
        {
            if (IsActive) return;
            if (Ammo <= 0) { Assets.GetSound("empty").Play(); return; }

            base.Activate(worm);
            fireRate.Reset();
            burst.Reset();
            Assets.GetSound("minigun_fire").Play(0.9f);
        }

        public override void Update()
        {
            if (!IsActive) return;

            fireRate.Update();
            burst.Update();

            if (fireRate.HasTimePeriodPassed())
            {
                Vector2 hit;
                if (CastRay(out hit))
                {
                    // Misma llamada que el original: explosion pequena (radio de efecto 1 m) en el punto de impacto
                    Effects.Explosion(Worm.Game, hit, damageToTerrainRadius, 1f, forceScaler, damageToWorm, Worm, "minigun_hit");
                }
            }

            if (burst.HasTimePeriodPassed(false))
            {
                Deactivate();
                Worm.Game.State.TriggerNextTurn();
            }
        }

        public override void Deactivate()
        {
            SetIsActive(false);
            base.Deactivate();
        }

        public override void Draw(SpriteBatch sb)
        {
            if (!IsActive || Worm == null) return;
            // Fogonazo parpadeante en la boca del canon (64 px de arma, empunadura en x=16)
            if (((int)(Clock.TotalMs / 45)) % 2 == 0)
            {
                Vector2 muzzle = HandPosition() + Worm.Target.Direction * 50f;
                Assets.FillCircle(sb, muzzle, 9, new Color(255, 170, 40, 200));
                Assets.FillCircle(sb, muzzle, 5, new Color(255, 250, 200, 255));
            }
        }
    }
}
