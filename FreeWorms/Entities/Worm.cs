using System;
using FarseerPhysics.Dynamics;
using FarseerPhysics.Dynamics.Contacts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace WormsMonoGame
{
    /// <summary>
    /// Port de Worm.ts + la parte de dano/muerte de WormAnimationManger.ts.
    /// Cuerpo: circulo desplazado hacia arriba (el origen del cuerpo son los pies) + sensor de pie.
    /// Se dibuja con sprites (reposo/camino/aire/muerte + banda del color del equipo).
    /// </summary>
    public class Worm
    {
        public const float DensityValue = 10f;
        public const int DirLeft = -1;
        public const int DirRight = 1;
        private const float FallDamageSpeed = 7f;     // m/s de cambio de velocidad a partir del cual hay dano
        private const float StationaryEpsilon = 0.02f;

        // Equivale a WormAnimationManger.playerAttentionSemaphore: mientras > 0 no se puede jugar.
        public static int AttentionSemaphore;

        public readonly GameSession Game;
        public readonly Team Team;
        public readonly string Name;
        public Body Body;
        public Fixture Fixture, FootSensor;
        public Target Target;
        public int Direction = 1;
        public float Speed = 1.2f;
        public float Health = 80;
        public float DamageTake;
        public bool IsDead;
        public readonly float RadiusMeters;

        private readonly Sprite sprite;
        private readonly Sprite gravestone;
        private readonly GameTimer soundDelay = new GameTimer(200);
        private double hurtCooldownMs;
        private BounceArrow arrow;
        private Vector2 lastVelocity;
        private bool dying;
        private bool grounded;
        private GameTimer dieTimer;
        private bool walkedThisFrame;

        public Worm(GameSession game, Team team, float xPx, float yPx)
        {
            Game = game;
            Team = team;
            Name = NameGenerator.RandomName();
            sprite = new Sprite(Sprites.WormIdle);
            sprite.OverlayColor = team.Color;
            gravestone = new Sprite(Sprites.Gravestone);

            // Radio a partir del ancho del sprite (igual que el original); 1 m si no hay textura
            RadiusMeters = sprite.HasTexture ? (sprite.FrameWidth / 2f) / Physics.WorldScale : 1.0f;

            Vector2 pos = Physics.VectorPixelToMeters(new Vector2(xPx, yPx));
            Body = Physics.CreateBody(pos, BodyType.Dynamic, this);
            Fixture = Physics.AddCircle(Body, RadiusMeters, DensityValue, new Vector2(0, -RadiusMeters));
            Fixture.Friction = 1f;
            Fixture.Restitution = 0.1f;
            Fixture.OnCollision += OnCollision;

            FootSensor = Physics.AddBox(Body, RadiusMeters, RadiusMeters / 2f, DensityValue, Vector2.Zero);
            FootSensor.IsSensor = true;

            Body.FixedRotation = true;
            Body.SleepingAllowed = false;

            Target = new Target(this);
            Physics.AddToFastAccess(Body);
        }

        public float RadiusPx { get { return RadiusMeters * Physics.WorldScale; } }
        public Vector2 PositionPx { get { return Physics.VectorMetersToPixels(Body.Position); } }

        // ---------- Estado ----------

        public BaseWeapon GetWeapon() { return Team.WeaponManager.GetCurrentWeapon(); }

        public bool IsActiveWorm()
        {
            return Team.GetCurrentWorm() == this && Game.State.GetCurrentPlayer().Team == Team;
        }

        public bool IsStationary()
        {
            return Body.LinearVelocity.Length() < StationaryEpsilon;
        }

        // Sustituye al contador canJump del original (beginContact/endContact del sensor de pie).
        public bool CanJump()
        {
            for (ContactEdge ce = Body.ContactList; ce != null; ce = ce.Next)
            {
                if (ce.Contact.IsTouching && ce.Other.UserData is TerrainBlock) return true;
            }
            return false;
        }

        private bool IsTouchingAnything()
        {
            for (ContactEdge ce = Body.ContactList; ce != null; ce = ce.Next)
                if (ce.Contact.IsTouching && !ce.Contact.FixtureA.IsSensor && !ce.Contact.FixtureB.IsSensor) return true;
            return false;
        }

        public void SyncVelocity() { lastVelocity = Body.LinearVelocity; }

        private bool OnCollision(Fixture a, Fixture b, Contact contact)
        {
            // Tocar el limite inferior (agua) mata al gusano (TerrainBoundary.beginContact)
            if (b.Body.UserData is TerrainBoundary && !IsDead && Health > 0)
            {
                Assets.GetSound("splash").Play();
                Hit(Health);
            }
            return true;
        }

        // ---------- Acciones ----------

        public void Fire()
        {
            if (!Game.State.HasNextTurnBeenTriggered())
            {
                BaseWeapon weapon = GetWeapon();
                weapon.Activate(this);
                if (arrow != null) arrow.IsFinished = true;
                weapon.ForceIndicator.Reset();
            }
        }

        private void StopArrow() { if (arrow != null) arrow.IsFinished = true; }

        public void Walk(int dir)
        {
            if (AttentionSemaphore == 0)
            {
                Vector2 p = Body.Position;
                Direction = dir;
                Target.ChangeDirection(dir);
                walkedThisFrame = true;
                Body.Position = new Vector2(p.X + dir * Speed / Physics.WorldScale, p.Y);
                PlayWalkingSound();
            }
            StopArrow();
        }

        /// <summary>Cambia hacia donde mira (y apunta) sin moverse; lo usan jetpack y cuerda.</summary>
        public void SetDirection(int dir)
        {
            Direction = dir;
            Target.ChangeDirection(dir);
        }

        public void WalkLeft() { Walk(DirLeft); }
        public void WalkRight() { Walk(DirRight); }

        public void Jump()
        {
            if (AttentionSemaphore == 0)
            {
                if (CanJump())
                {
                    Body.ApplyLinearImpulse(new Vector2(Direction, -2f) * (1.5f * DensityValue));
                    Assets.GetSound("jump").Play(0.6f);
                }
                StopArrow();
            }
        }

        public void BackFlip()
        {
            if (AttentionSemaphore == 0)
            {
                if (CanJump())
                {
                    Body.ApplyLinearImpulse(new Vector2(-Direction, -2f) * (2.3f * DensityValue));
                    Assets.GetSound("backflip").Play(0.6f);
                }
                StopArrow();
            }
        }

        private void PlayWalkingSound()
        {
            if (soundDelay.HasTimePeriodPassed())
                Assets.GetSound(((int)sprite.CurrentFrame) % 2 == 0 ? "step1" : "step2").Play(0.5f);
        }

        public void ActivateWorm()
        {
            arrow = new BounceArrow(PositionPx);
            Game.MiscEffects.Add(arrow);
        }

        public void Hit(float damage) { Hit(damage, null); }

        public void Hit(float damage, Worm cause)
        {
            if (IsDead) return;
            DamageTake += damage;

            // Un gusano tiene 2 fixtures y los impactos llegan varias veces por frame: una sola voz cada 450 ms
            if (hurtCooldownMs <= 0)
            {
                hurtCooldownMs = 450;
                Assets.GetSound("hurt" + Utilities.Random(1, 2)).Play(0.8f);

                if (cause != null && cause != this && cause.Team == Team)
                    Assets.GetSound("oops").Play(0.8f);
                else if (cause != null)
                    Assets.PickRandomSound("taunt1", "taunt2").Play(0.8f);
            }
        }

        // ---------- Actualizacion ----------

        public void Update()
        {
            if (IsDead) return;

            soundDelay.Update();
            if (hurtCooldownMs > 0) hurtCooldownMs -= Clock.DeltaMs;

            grounded = CanJump();
            UpdateAnimation();
            sprite.Update();
            walkedThisFrame = false;

            // Dano por caida: cambio brusco de velocidad mientras hay contacto (sustituye a postSolve).
            Vector2 v = Body.LinearVelocity;
            if (IsTouchingAnything())
            {
                float dv = (lastVelocity - v).Length();
                if (dv > FallDamageSpeed)
                {
                    float damage = Math.Min(10f, 1f + (dv - FallDamageSpeed) * 1.5f);
                    Hit(damage);
                    if (dv > FallDamageSpeed * 2.2f) Assets.GetSound("land").Play();
                }
            }
            lastVelocity = v;

            if (IsActiveWorm()) GetWeapon().Update();

            UpdateDamageAndDeath();
        }

        // Elige la hoja de sprites segun el estado
        private void UpdateAnimation()
        {
            if (dying)
                sprite.SetDef(Sprites.WormDie, true, true);
            else if (!grounded && Body.LinearVelocity.Length() > 0.5f)
                sprite.SetDef(Sprites.WormAir, false, false);
            else if (walkedThisFrame)
                sprite.SetDef(Sprites.WormWalk, false, false);
            else
                sprite.SetDef(Sprites.WormIdle, false, false);
        }

        // Port de la parte de WormAnimationManger.update() que gestiona dano y muerte.
        private void UpdateDamageAndDeath()
        {
            bool allStationary = Game.WormManager.AreAllWormsStationary();

            if (dying)
            {
                dieTimer.Update();
                if (dieTimer.HasTimePeriodPassed())
                {
                    dying = false;
                    IsDead = true;
                    ParticleEffect boom = Effects.Explosion(Game, Body.Position, 40, Physics.PixelToMeters(50), 20, 10, null, null);
                    boom.OnFinish = delegate { AttentionSemaphore--; };
                }
                return;
            }

            if (allStationary && Health <= 0 && AttentionSemaphore == 0 && !IsDead)
            {
                AttentionSemaphore++;
                Game.Camera.PanToPosition(PositionPx);
                dying = true;
                dieTimer = new GameTimer(1200);
                Assets.PickRandomSound("die1", "die2", "die3").Play();
                return;
            }

            if (allStationary && DamageTake > 0)
            {
                AttentionSemaphore++;
                DamageToast toast = new DamageToast(PositionPx, DamageTake, Team.Color);
                toast.OnFinish = delegate
                {
                    AttentionSemaphore--;
                    // Si el gusano se hirio a si mismo, termina su turno
                    if (Game.State.GetCurrentPlayer().Team.GetCurrentWorm() == this)
                        Game.State.TriggerNextTurn();
                };
                Game.ParticleEffects.Add(toast);
                Health = Math.Max(0, Health - DamageTake);
                DamageTake = 0;
            }
        }

        // ---------- Dibujo ----------

        public void Draw(SpriteBatch sb)
        {
            Vector2 feet = PositionPx;
            float r = RadiusPx;

            if (IsDead)
            {
                DrawGravestone(sb, feet);
                return;
            }

            bool aiming = IsActiveWorm() && !dying && !Game.GameOver;

            // Arma en la mano (detras del cuerpo no: se dibuja encima, como un brazo extendido)
            if (sprite.HasTexture) DrawBody(sb, feet);
            else DrawPlaceholder(sb, feet, r);

            if (aiming) DrawHeldWeapon(sb, feet, r);
            // El arma es compartida por todo el equipo: solo la dibuja el gusano en turno (evita dibujarla 4 veces)
            if (Team.GetCurrentWorm() == this) GetWeapon().Draw(sb);
            if (aiming) Target.Draw(sb);

            // Cajas de nombre y salud
            PixelFont.DrawLabel(sb, Name, feet + new Vector2(0, -r * 2f - 46), Team.Color, 2);
            PixelFont.DrawLabel(sb, ((int)Math.Floor(Health)).ToString(), feet + new Vector2(0, -r * 2f - 24), Team.Color, 2);

            if (IsActiveWorm()) GetWeapon().ForceIndicator.Draw(sb, this);
        }

        private void DrawBody(SpriteBatch sb, Vector2 feet)
        {
            // Los sprites miran a la derecha; se espejan al mirar a la izquierda.
            // Origen = centro-abajo del fotograma, que coincide con los pies del cuerpo fisico.
            SpriteEffects fx = Direction == DirLeft ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            sprite.OverlayColor = Team.Color;
            sprite.Draw(sb, feet, fx, 0f, new Vector2(sprite.FrameWidth / 2f, sprite.FrameHeight), Color.White, 1f);
        }

        private void DrawHeldWeapon(SpriteBatch sb, Vector2 feet, float r)
        {
            BaseWeapon w = GetWeapon();
            if (w.HeldSprite == null || !w.HeldSprite.HasTexture || !w.RequiresAiming) return;
            if (w.IsActive && !w.HeldWhileActive) return;

            Vector2 hand = feet + new Vector2(Direction * 7f, -r * 0.8f);
            float angle = Utilities.VectorToAngle(Target.Direction);
            SpriteEffects fx = Direction == DirLeft ? SpriteEffects.FlipVertically : SpriteEffects.None;
            w.HeldSprite.Draw(sb, hand, fx, angle, w.HeldOrigin, Color.White, 1f);
        }

        private void DrawPlaceholder(SpriteBatch sb, Vector2 feet, float r)
        {
            Vector2 center = feet + new Vector2(0, -r);
            Assets.FillCircle(sb, center, r, Team.Color);
            Assets.FillCircle(sb, center, r - 3, Color.Lerp(Team.Color, Color.White, 0.35f));
            float ex = Direction * r * 0.35f;
            Assets.FillCircle(sb, center + new Vector2(ex - 5, -r * 0.2f), 5, Color.White);
            Assets.FillCircle(sb, center + new Vector2(ex + 5, -r * 0.2f), 5, Color.White);
            Assets.FillCircle(sb, center + new Vector2(ex - 5 + Direction * 2, -r * 0.2f), 2, Color.Black);
            Assets.FillCircle(sb, center + new Vector2(ex + 5 + Direction * 2, -r * 0.2f), 2, Color.Black);
        }

        private void DrawGravestone(SpriteBatch sb, Vector2 feet)
        {
            if (gravestone.HasTexture)
            {
                gravestone.Draw(sb, feet + new Vector2(0, 3), SpriteEffects.None, 0f,
                    new Vector2(gravestone.FrameWidth / 2f, gravestone.FrameHeight), Color.White, 1f);
                return;
            }
            float r = RadiusPx;
            Color stone = new Color(150, 150, 160);
            Assets.FillRect(sb, feet.X - r * 0.5f, feet.Y - r * 1.5f, r, r * 1.5f, stone);
            Assets.FillCircle(sb, new Vector2(feet.X, feet.Y - r * 1.5f), r * 0.5f, stone);
            Assets.FillRect(sb, feet.X - 2, feet.Y - r * 1.4f, 4, r * 0.8f, Team.Color);
            Assets.FillRect(sb, feet.X - r * 0.25f, feet.Y - r * 1.2f, r * 0.5f, 4, Team.Color);
        }
    }
}
