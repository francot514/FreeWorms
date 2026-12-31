using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace WormsMonoGame
{
    /// <summary>
    /// Port de RayWeapon.ts + Shotgun.ts: dispara dos cartuchos con un rayo; el impacto deforma
    /// el terreno y empuja/daña gusanos cercanos. La animacion original se sustituye por un temporizador.
    /// </summary>
    public class Shotgun : RayWeapon
    {
        private const int ShotsPerTurn = 2;
        private readonly GameTimer betweenShots = new GameTimer(300);
        private int shotsTaken;
        private Vector2 lastHit;
        private double flashMs;

        public Shotgun(int ammo) : base("Shotgun", ammo)
        {
            // La escopeta no usa barra de fuerza (ForceIndicator(0) -> no requerida)
            damageToTerrainRadius = 30;
            damageToWorm = 30;
            forceScaler = 40;
            HeldSprite = new Sprite(Sprites.HeldShotgun);
            HeldOrigin = new Vector2(16, 7);
            HeldWhileActive = true;
        }

        public override void Activate(Worm worm)
        {
            if (!IsActive)
            {
                base.Activate(worm);
                betweenShots.Reset();
                shotsTaken = 0;
                Assets.GetSound("shotgun_reload").Play(0.3f);
            }
        }

        public override void Update()
        {
            if (!IsActive) return;

            betweenShots.Update();
            if (flashMs > 0) flashMs -= Clock.DeltaMs;

            if (betweenShots.HasTimePeriodPassed())
            {
                Fire();
                shotsTaken++;
                if (shotsTaken >= ShotsPerTurn)
                {
                    Worm.Game.State.TriggerNextTurn();
                    Deactivate();
                }
            }
        }

        private void Fire()
        {
            Assets.GetSound("shotgun_fire").Play();
            Vector2 hit;
            if (CastRay(out hit))
            {
                lastHit = hit;
                flashMs = 120;
                Worm.Game.Terrain.AddToDeformBatch(Physics.MetersToPixels(hit.X), Physics.MetersToPixels(hit.Y), damageToTerrainRadius);

                float radiusM = Physics.PixelToMeters(damageToTerrainRadius * 1.6f);
                Physics.ApplyToNearbyObjects(hit, radiusM, delegate(FarseerPhysics.Dynamics.Fixture f, Vector2 epicenter)
                {
                    Worm victim = f.Body.UserData as Worm;
                    if (victim == null || f.IsSensor) return;
                    victim.Hit(damageToWorm, Worm);
                    Vector2 push = Worm.Target.Direction * forceScaler;
                    f.Body.ApplyLinearImpulse(push);
                    victim.SyncVelocity();
                });
            }
        }

        public override void Deactivate()
        {
            SetIsActive(false);
            base.Deactivate();
        }

        public override void Draw(SpriteBatch sb)
        {
            if (flashMs > 0)
                Assets.FillCircle(sb, Physics.VectorMetersToPixels(lastHit), 10, Color.Yellow);
        }
    }
}
