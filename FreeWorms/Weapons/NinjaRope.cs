using System;
using FarseerPhysics.Dynamics;
using FarseerPhysics.Dynamics.Joints;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace WormsMonoGame
{
    /// <summary>
    /// Port de NinjaRope.ts. Dispara un gancho en la direccion de la mira; si engancha, el gusano queda
    /// colgado de una junta de distancia. W / S acortan / alargan la cuerda, A / D balancean, ESPACIO suelta.
    /// (El original usaba una cadena de segmentos; aqui es una sola junta blanda, mucho mas estable.)
    /// </summary>
    public class NinjaRope : BaseWeapon
    {
        private const float MaxLength = 20f;   // m (40 segmentos de 0.5 m en el original)
        private const float MinLength = 1.2f;
        private const float ReelSpeed = 0.08f; // m por frame
        private const float SwingAccel = 10f;  // m/s2

        private Body anchor;
        private DistanceJoint joint;
        private float length;
        private readonly Sprite hook = new Sprite(Sprites.NinjaHook);

        public NinjaRope(int ammo) : base("Ninja Rope", ammo) { }

        public override bool BlocksWormControl { get { return IsActive; } }
        public override bool TriggerOnPress { get { return true; } }
        public override bool DeactivateOnTurnEnd { get { return true; } }

        private Vector2 ChestMeters(Worm w) { return w.Body.Position + new Vector2(0, -w.RadiusMeters); }

        public override void Activate(Worm worm)
        {
            if (IsActive) { Deactivate(); return; }
            if (Ammo <= 0) { Assets.GetSound("empty").Play(); return; }

            Assets.GetSound("rope_fire").Play(0.8f);

            Vector2 chest = ChestMeters(worm);
            Vector2 hit;
            if (!Physics.ShotRay(chest, worm.Target.Direction, worm.Body, out hit)
                || (hit - chest).Length() > MaxLength)
            {
                Assets.GetSound("empty").Play(0.6f);   // no engancha: fuera de alcance
                return;
            }

            base.Activate(worm);                        // gasta municion y se marca activa
            length = Math.Max(MinLength, (hit - chest).Length());

            anchor = Physics.CreateBody(hit, BodyType.Static, null);
            joint = Physics.CreateDistanceJoint(anchor, worm.Body, Vector2.Zero, new Vector2(0, -worm.RadiusMeters), length);
            Assets.GetSound("rope_hit").Play(0.8f);
        }

        public override void Deactivate()
        {
            bool wasAttached = joint != null;
            if (joint != null) { Physics.RemoveJoint(joint); joint = null; }
            if (anchor != null) { Physics.DestroyBody(anchor); anchor = null; }
            if (wasAttached) Assets.GetSound("rope_release").Play(0.6f);

            SetIsActive(false);
            base.Deactivate();
        }

        public override void Update()
        {
            if (!IsActive || joint == null) return;
            if (Worm.IsDead) { Deactivate(); return; }

            // Si el gusano se acerco al anclaje la cuerda queda floja: se acorta para no empujarlo
            float dist = (ChestMeters(Worm) - anchor.Position).Length();
            if (dist + 0.1f < length) length = Math.Max(MinLength, dist + 0.1f);

            if (Input.IsDown(Controls.AimUp)) length = Math.Max(MinLength, length - ReelSpeed);
            if (Input.IsDown(Controls.AimDown)) length = Math.Min(MaxLength, length + ReelSpeed);
            joint.Length = length;

            int swing = 0;
            if (Input.IsDown(Controls.WalkLeft)) swing = -1;
            if (Input.IsDown(Controls.WalkRight)) swing = 1;
            if (swing != 0)
            {
                Worm.SetDirection(swing);
                Worm.Body.ApplyLinearImpulse(new Vector2(swing * SwingAccel * Worm.Body.Mass / 60f, 0f));
                Worm.SyncVelocity();
            }

            if (Input.IsPressed(Controls.Jump)) Deactivate();   // soltar
        }

        public override void Draw(SpriteBatch sb)
        {
            if (!IsActive || anchor == null || Worm == null) return;

            Vector2 a = Physics.VectorMetersToPixels(anchor.Position);
            Vector2 b = Physics.VectorMetersToPixels(ChestMeters(Worm));

            Assets.DrawLine(sb, a, b, new Color(60, 40, 24), 5);
            Assets.DrawLine(sb, a, b, new Color(226, 196, 140), 3);

            if (hook.HasTexture)
            {
                Vector2 toAnchor = a - b;
                float angle = (float)Math.Atan2(toAnchor.Y, toAnchor.X) + MathHelper.PiOver2;
                // El gancho apunta hacia arriba en el sprite: se gira para que la punta mire a la pared
                hook.Draw(sb, a, SpriteEffects.None, angle, new Vector2(hook.FrameWidth / 2f, 2f), Color.White, 1f);
            }
            else
            {
                Assets.FillCircle(sb, a, 4, Color.Gray);
            }
        }
    }
}
