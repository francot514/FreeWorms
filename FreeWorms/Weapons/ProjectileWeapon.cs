using System;
using FarseerPhysics.Dynamics;
using FarseerPhysics.Dynamics.Contacts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace WormsMonoGame
{
    /// <summary>Port de ProjectileWeapon.ts: proyectil que explota al primer contacto.</summary>
    public class ProjectileWeapon : BaseWeapon
    {
        protected Body body;
        protected Fixture fixture;
        protected readonly Sprite projectileSprite;
        protected float effectedRadius;     // metros
        protected float explosionRadius = 70;   // pixeles
        protected float explosiveForce = 60;
        protected float maxDamage = 50;
        protected bool isLive;
        private bool contactHappened;
        private readonly float projectileRadiusMeters;

        public ProjectileWeapon(string name, int ammo, SpriteDef projectileDef) : base(name, ammo)
        {
            projectileSprite = new Sprite(projectileDef);
            effectedRadius = Physics.PixelToMeters(60);
            ForceIndicator.SetMaxForce(120);
            projectileRadiusMeters = projectileSprite.HasTexture
                ? (projectileSprite.FrameWidth / 4f) / Physics.WorldScale
                : 0.25f;
        }

        public Vector2 Position { get { return body.Position; } }

        protected virtual void SetupDirectionAndForce(Worm worm)
        {
            Vector2 dir = worm.Target.Direction;
            Vector2 initialPos = worm.Body.Position + dir * 1.5f;
            Vector2 initialVelocity = dir * ForceIndicator.GetForce();
            SetupPhysicsBodies(initialPos, initialVelocity);
        }

        protected virtual void SetupPhysicsBodies(Vector2 initialPos, Vector2 initialVelocity)
        {
            body = Physics.CreateBody(initialPos, BodyType.Dynamic, this);
            body.Rotation = Utilities.VectorToAngle(initialVelocity);
            fixture = Physics.AddCircle(body, projectileRadiusMeters, 50f, Vector2.Zero);
            fixture.Friction = 3.5f;
            fixture.Restitution = 0.6f;
            fixture.OnCollision += OnCollision;

            body.ApplyLinearImpulse(initialVelocity);
            body.AngularVelocity = initialVelocity.X >= 0 ? 0.7f : -0.7f;
            Physics.AddToFastAccess(body);
        }

        // Se marca el contacto y se explota en Update: no se puede modificar el mundo dentro del Step.
        private bool OnCollision(Fixture a, Fixture b, Contact contact)
        {
            if (isActive && isLive) contactHappened = true;
            return true;
        }

        public override void Deactivate()
        {
            base.Deactivate();
            isLive = false;
        }

        public override void Activate(Worm worm)
        {
            if (worm.Game.State.GetCurrentPlayer().Team.GetCurrentWorm() == worm && Ammo > 0 && !IsActive)
            {
                isLive = true;
                contactHappened = false;
                base.Activate(worm);
                SetupDirectionAndForce(worm);
                Assets.GetSound("rocket_launch").Play(0.9f);
            }
        }

        public override void Update()
        {
            if (isActive && isLive) projectileSprite.Update();   // llama del cohete

            if (isActive && isLive && contactHappened)
            {
                Worm.Game.State.TriggerNextTurn();
                Effects.Explosion(Worm.Game, body.Position, explosionRadius, effectedRadius,
                    explosiveForce, maxDamage, Worm, null);
                Deactivate();
            }

            if (!isLive && isActive)
            {
                Physics.DestroyBody(body);
                body = null;
                isActive = false;
            }
        }

        public override void Draw(SpriteBatch sb)
        {
            if (!(isActive && isLive) || body == null) return;
            Vector2 pos = Physics.VectorMetersToPixels(body.Position);
            if (projectileSprite.HasTexture)
            {
                // El cohete apunta hacia donde se mueve (el cuerpo fisico puede girar sobre si mismo)
                float angle = body.LinearVelocity.Length() > 0.5f ? Utilities.VectorToAngle(body.LinearVelocity) : body.Rotation;
                projectileSprite.Draw(sb, pos, false, angle,
                    new Vector2(projectileSprite.FrameWidth / 2f, projectileSprite.FrameHeight / 2f), Color.White);
            }
            else
            {
                // Reserva: cohete simple (cuerpo + punta)
                float r = projectileRadiusMeters * Physics.WorldScale;
                Vector2 dir = Utilities.AngleToVector(body.Rotation);
                Assets.FillCircle(sb, pos, r + 2, new Color(60, 70, 60));
                Assets.FillCircle(sb, pos + dir * (r + 2), r, new Color(200, 60, 40));
            }
        }
    }

    public class Bazooka : ProjectileWeapon
    {
        public Bazooka(int ammo) : base("Bazooka", ammo, Sprites.Rocket)
        {
            HeldSprite = new Sprite(Sprites.HeldBazooka);
            HeldOrigin = new Vector2(14, 12);
        }
    }
}
