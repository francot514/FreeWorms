using System;
using FarseerPhysics.Dynamics;
using FarseerPhysics.Dynamics.Contacts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace WormsMonoGame
{
    /// <summary>Port de ThrowableWeapon.ts: granadas y dinamita con temporizador de detonacion.</summary>
    public class ThrowableWeapon : BaseWeapon
    {
        public const float Density = 50f;
        protected Body body;
        protected Fixture fixture;
        protected readonly Sprite sprite;
        protected GameTimer detonationTimer = new GameTimer(5000);
        protected float effectedRadius;
        protected float explosiveForce = 50;
        protected float explosionRadius = 40;
        protected float maxDamage = 30;
        protected string impactSound = "grenade_bounce";
        protected bool isDynamite;
        protected Color placeholderColor = new Color(70, 110, 60);
        private int hasImpacted;
        private readonly float radiusMeters;

        public ThrowableWeapon(string name, int ammo, SpriteDef spriteDef) : base(name, ammo)
        {
            ForceIndicator.SetMaxForce(40);
            sprite = new Sprite(spriteDef);
            effectedRadius = Physics.PixelToMeters(50);
            radiusMeters = sprite.HasTexture ? Math.Max(0.2f, sprite.FrameWidth * 0.4f / Physics.WorldScale) : 0.25f;
        }

        public Vector2 Position { get { return body.Position; } }

        private bool OnCollision(Fixture a, Fixture b, Contact contact)
        {
            if (hasImpacted == 0) Assets.GetSound(impactSound).Play(0.6f);
            hasImpacted++;
            return true;
        }

        private void OnSeparation(Fixture a, Fixture b) { hasImpacted--; }

        protected virtual void SetupPhysicsBodies(Vector2 initialPos, Vector2 initialVelocity)
        {
            body = Physics.CreateBody(initialPos, BodyType.Dynamic, this);
            if (!isDynamite) body.Rotation = Utilities.VectorToAngle(initialVelocity);
            fixture = Physics.AddCircle(body, radiusMeters, Density, Vector2.Zero);
            fixture.Friction = 3.5f;
            fixture.Restitution = 0.6f;
            fixture.OnCollision += OnCollision;
            fixture.OnSeparation += OnSeparation;
            hasImpacted = 0;

            body.LinearVelocity = initialVelocity;
            if (!isDynamite) body.AngularVelocity = initialVelocity.X >= 0 ? 0.7f : -0.7f;
            Physics.AddToFastAccess(body);
        }

        protected virtual void SetupDirectionAndForce(Worm worm)
        {
            Vector2 dir = worm.Target.Direction;
            Vector2 initialPos = worm.Body.Position + dir * 1.5f;
            SetupPhysicsBodies(initialPos, dir * ForceIndicator.GetForce());
        }

        protected virtual void PlayWormVoice()
        {
            Assets.PickRandomSound("shout1", "shout2", "shout3").Play();
        }

        public override void Activate(Worm worm)
        {
            if (Ammo > 0 && !IsActive)
            {
                detonationTimer.Reset();
                PlayWormVoice();
                base.Activate(worm);
                SetupDirectionAndForce(worm);
            }
            else
            {
                Assets.GetSound("empty").Play();
            }
        }

        public override void Deactivate()
        {
            Assets.GetSound("fuse").Stop();   // por si era dinamita con la mecha encendida
            SetIsActive(false);
            base.Deactivate();
        }

        protected void Detonate()
        {
            Worm.Game.State.TriggerNextTurn();
            Effects.Explosion(Worm.Game, body.Position, explosionRadius, effectedRadius,
                explosiveForce, maxDamage, Worm, null);
            Physics.DestroyBody(body);
            body = null;
            Deactivate();
        }

        public override void Update()
        {
            if (!IsActive || body == null) return;
            if (detonationTimer.HasTimePeriodPassed()) { Detonate(); return; }
            detonationTimer.Update();
        }

        public override void Draw(SpriteBatch sb)
        {
            if (!IsActive || body == null) return;
            Vector2 pos = Physics.VectorMetersToPixels(body.Position);
            float r = radiusMeters * Physics.WorldScale;

            float labelUp = 34;
            if (sprite.HasTexture)
            {
                // La dinamita no rota: se apoya con la base del sprite sobre el fondo del circulo fisico
                Vector2 origin = isDynamite
                    ? new Vector2(sprite.FrameWidth / 2f, sprite.FrameHeight - r)
                    : new Vector2(sprite.FrameWidth / 2f, sprite.FrameHeight / 2f);
                sprite.Draw(sb, pos, false, isDynamite ? 0f : body.Rotation, origin, Color.White);
                if (isDynamite) labelUp = sprite.FrameHeight + 6;
            }
            else
                Assets.FillCircle(sb, pos, r + 3, placeholderColor);

            int secondsLeft = (int)Math.Ceiling(Math.Max(0, detonationTimer.GetTimeLeft()) / 1000.0);
            PixelFont.DrawLabel(sb, secondsLeft.ToString(), pos + new Vector2(24, -labelUp), Color.Red, 2);
        }
    }

    public class HandGrenade : ThrowableWeapon
    {
        public HandGrenade(int ammo) : base("Hand Grenade", ammo, Sprites.Grenade)
        {
            explosionRadius = 80;
            effectedRadius = Physics.PixelToMeters(200);
            explosiveForce = 80;
            maxDamage = 25;
            detonationTimer = new GameTimer(4000);
            impactSound = "GRENADEIMPACT";
        }
    }

    public class HolyGrenade : ThrowableWeapon
    {
        public HolyGrenade(int ammo) : base("Holy Grenade", ammo, Sprites.HolyGrenade)
        {
            explosionRadius = 145;
            effectedRadius = Physics.PixelToMeters(360);
            explosiveForce = 120;
            maxDamage = 50;
            detonationTimer = new GameTimer(6000);
            impactSound = "holy_bounce";
            placeholderColor = new Color(230, 200, 60);
        }

        private bool chantPlayed;

        public override void Activate(Worm worm)
        {
            chantPlayed = false;
            base.Activate(worm);
        }

        public override void Update()
        {
            // Mismo umbral que el original (timeLeftInSec/10 <= 2  ->  <= 1.2 s restantes), pero una sola vez
            if (IsActive && !chantPlayed && detonationTimer.GetTimeLeft() <= 1200)
            {
                chantPlayed = true;
                Assets.GetSound("holy_chant").Play();
            }
            base.Update();
        }
    }

    public class Dynamite : ThrowableWeapon
    {
        public Dynamite(int ammo) : base("Dynamite", ammo, Sprites.Dynamite)
        {
            isDynamite = true;
            explosionRadius = 100;
            effectedRadius = Physics.PixelToMeters(explosionRadius * 1.8f);
            explosiveForce = 95;
            RequiresAiming = false;
            placeholderColor = new Color(190, 40, 40);
        }

        protected override void PlayWormVoice() { Assets.GetSound("taunt1").Play(); }

        // La dinamita se deja caer en la posicion del gusano, sin velocidad.
        protected override void SetupDirectionAndForce(Worm worm)
        {
            SetupPhysicsBodies(worm.Body.Position, Vector2.Zero);
            body.FixedRotation = true;
        }

        public override void Update()
        {
            if (IsActive)
            {
                sprite.Update();
                Assets.GetSound("fuse").PlayLoop(0.4f);
                base.Update();
            }
        }
    }
}
