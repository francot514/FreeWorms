using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace WormsMonoGame
{
    /// <summary>
    /// Port de JetPack.ts. Pulsar disparo para ponerse / quitarse la mochila. Con ella puesta:
    /// W = subir, A/D = izquierda/derecha. Consume combustible mientras propulsa.
    /// El empuje se calcula como aceleracion (el original usaba un impulso fijo que no vencia a la gravedad).
    /// </summary>
    public class JetPack : BaseWeapon
    {
        private const float InitialFuel = 20f;
        private const float FuelPerFrame = 0.09f;
        private const float ThrustAccel = 16f;   // m/s2 por unidad de forceDir (la gravedad es 10)
        private const float MaxSpeed = 12f;      // m/s

        private float fuel = InitialFuel;
        private Vector2 forceDir;
        private readonly Sprite pack = new Sprite(Sprites.Jetpack);
        private readonly Sprite flameDown = new Sprite(Sprites.JetpackFlameDown);
        private readonly Sprite flameSide = new Sprite(Sprites.JetpackFlameSide);

        public JetPack(int ammo) : base("Jet Pack", ammo)
        {
            RequiresAiming = false;
        }

        public override bool BlocksWormControl { get { return IsActive; } }
        public override bool TriggerOnPress { get { return true; } }
        public override bool DeactivateOnTurnEnd { get { return true; } }

        public override void Activate(Worm worm)
        {
            if (IsActive)
            {
                Deactivate();
            }
            else if (Ammo > 0)
            {
                fuel = InitialFuel;
                base.Activate(worm);
            }
            else
            {
                Assets.GetSound("empty").Play();
            }
        }

        public override void Deactivate()
        {
            Assets.GetSound("jetpack_loop").Stop();
            SetIsActive(false);
            fuel = InitialFuel;
            forceDir = Vector2.Zero;
            base.Deactivate();
        }

        public override void Update()
        {
            if (!IsActive) return;
            if (fuel <= 0 || Worm.IsDead) { Deactivate(); return; }

            forceDir = Vector2.Zero;
            if (Input.IsDown(Controls.AimUp)) forceDir.Y = -1f;
            if (Input.IsDown(Controls.WalkLeft)) { forceDir.X = -1.2f; Worm.SetDirection(Worm.DirLeft); }
            if (Input.IsDown(Controls.WalkRight)) { forceDir.X = 1.2f; Worm.SetDirection(Worm.DirRight); }

            if (forceDir.LengthSquared() > 0)
            {
                Assets.GetSound("jetpack_loop").PlayLoop(0.55f);
                fuel -= FuelPerFrame;

                Body_ApplyThrust();

                flameDown.Update();
                flameSide.Update();
            }
            else
            {
                Assets.GetSound("jetpack_loop").Stop();
            }
        }

        private void Body_ApplyThrust()
        {
            FarseerPhysics.Dynamics.Body body = Worm.Body;
            body.ApplyLinearImpulse(forceDir * (ThrustAccel * body.Mass / 60f));

            Vector2 v = body.LinearVelocity;
            float speed = v.Length();
            if (speed > MaxSpeed) body.LinearVelocity = v * (MaxSpeed / speed);
            Worm.SyncVelocity();   // el empuje no cuenta como golpe de caida
        }

        public override void Draw(SpriteBatch sb)
        {
            if (!IsActive || Worm == null) return;

            Vector2 feet = Worm.PositionPx;
            float r = Worm.RadiusPx;
            int dir = Worm.Direction;
            Vector2 packPos = feet + new Vector2(-dir * r * 0.7f, -r - 2f);
            SpriteEffects fx = dir == Worm.DirLeft ? SpriteEffects.FlipHorizontally : SpriteEffects.None;

            if (pack.HasTexture)
            {
                pack.Draw(sb, packPos, fx, 0f, new Vector2(pack.FrameWidth / 2f, pack.FrameHeight / 2f), Color.White, 1f);

                if (forceDir.Y != 0 && flameDown.HasTexture)
                    flameDown.Draw(sb, packPos + new Vector2(0, 12), SpriteEffects.None, 0f, new Vector2(flameDown.FrameWidth / 2f, 0), Color.White, 1f);

                if (forceDir.X != 0 && flameSide.HasTexture)
                {
                    // El sprite apunta a la izquierda (origen = borde derecho): empuje a la derecha -> llama a la izquierda
                    SpriteEffects sfx = forceDir.X < 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
                    flameSide.Draw(sb, packPos + new Vector2(0, 6), sfx, 0f,
                        new Vector2(flameSide.FrameWidth, flameSide.FrameHeight / 2f), Color.White, 1f);
                }
            }
            else
            {
                Assets.FillRect(sb, packPos.X - 8, packPos.Y - 14, 16, 28, new Color(120, 130, 150));
            }

            PixelFont.DrawLabel(sb, ((int)Math.Floor(fuel)).ToString(), feet + new Vector2(38, -r * 2f - 6), Color.Red, 2);
        }
    }
}
