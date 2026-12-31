using System;
using System.Collections.Generic;
using FarseerPhysics.Dynamics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace WormsMonoGame
{
    /// <summary>Interfaz comun de las animaciones que gestiona EffectsManager.</summary>
    public interface IEffect
    {
        bool Finished { get; }
        void Update();
        void Draw(SpriteBatch sb);
    }

    /// <summary>Port de EffectsManager (Effects.ts / ParticleEffect.ts).</summary>
    public class EffectsManager
    {
        private readonly List<IEffect> effects = new List<IEffect>();

        public void Add(IEffect e) { effects.Add(e); }
        public void StopAll() { effects.Clear(); }
        public bool AreAllAnimationsFinished() { return effects.Count == 0; }

        public void Update()
        {
            for (int i = effects.Count - 1; i >= 0; i--)
            {
                effects[i].Update();
                if (effects[i].Finished) effects.RemoveAt(i);
            }
        }

        public void Draw(SpriteBatch sb)
        {
            for (int i = 0; i < effects.Count; i++) effects[i].Draw(sb);
        }
    }

    /// <summary>
    /// Explosion procedural (circulos que se expanden). El original usaba una hoja de sprites;
    /// aqui se genera por codigo para no depender de assets.
    /// </summary>
    public class ParticleEffect : IEffect
    {
        private readonly Vector2 position;
        private readonly float maxRadius;
        private readonly GameTimer timer = new GameTimer(700);
        private readonly Sprite sprite = new Sprite(Sprites.Explosion);
        public Action OnFinish;
        private bool finished;

        public ParticleEffect(float x, float y, float radius)
        {
            position = new Vector2(x, y);
            maxRadius = radius;
        }

        public bool Finished { get { return finished; } }

        public void Update()
        {
            timer.Update();
            if (timer.HasTimePeriodPassed(false) && !finished)
            {
                finished = true;
                if (OnFinish != null) OnFinish();
            }
        }

        public void Draw(SpriteBatch sb)
        {
            float t = MathHelper.Clamp((float)(timer.Delta / timer.TimePeriod), 0f, 1f);

            if (sprite.HasTexture)
            {
                // Hoja de 12 fotogramas; la bola de fuego ocupa ~120 px de los 128 del fotograma
                int frame = Math.Min(sprite.TotalFrames - 1, (int)(t * sprite.TotalFrames));
                float scale = (maxRadius * 2f) / 120f;
                sprite.DrawFrame(sb, frame, position, SpriteEffects.None, 0f,
                    new Vector2(sprite.FrameWidth / 2f, sprite.FrameHeight / 2f), Color.White, scale);
                return;
            }

            byte alpha = (byte)(255 * (1f - t));
            Assets.FillCircle(sb, position, maxRadius * (0.4f + 0.6f * t), new Color((byte)255, (byte)140, (byte)20, alpha));
            Assets.FillCircle(sb, position, maxRadius * 0.55f * (0.4f + 0.6f * t), new Color((byte)255, (byte)230, (byte)120, alpha));
        }
    }

    /// <summary>Port de ToostMessage (HealthReduction.ts): numero de dano que sube y se desvanece.</summary>
    public class DamageToast : IEffect
    {
        private Vector2 position;
        private readonly string message;
        private readonly Color color;
        private readonly GameTimer timer = new GameTimer(2700);
        public Action OnFinish;
        private bool finished;

        public DamageToast(Vector2 pos, float damage, Color color)
        {
            position = new Vector2(pos.X, pos.Y - 70);
            message = ((int)Math.Floor(damage)).ToString();
            this.color = color;
        }

        public bool Finished { get { return finished; } }

        public void Update()
        {
            timer.Update();
            position.Y -= 0.7f;
            if (timer.HasTimePeriodPassed(false) && !finished)
            {
                finished = true;
                if (OnFinish != null) OnFinish();
            }
        }

        public void Draw(SpriteBatch sb)
        {
            PixelFont.DrawLabel(sb, message, position, color, 2);
        }
    }

    /// <summary>Flecha que rebota sobre el gusano activo (BounceArrow).</summary>
    public class BounceArrow : IEffect
    {
        private readonly Vector2 basePos;
        private readonly Sprite sprite = new Sprite(Sprites.Arrow);
        public bool IsFinished;

        public BounceArrow(Vector2 pos) { basePos = pos; }
        public bool Finished { get { return IsFinished; } }
        public void Update() { }

        public void Draw(SpriteBatch sb)
        {
            float bounce = (float)Math.Abs(Math.Sin(Clock.TotalMs * 0.006)) * 18f;
            if (sprite.HasTexture)
            {
                sprite.Draw(sb, new Vector2(basePos.X, basePos.Y - 112 - bounce), SpriteEffects.None, 0f,
                    new Vector2(sprite.FrameWidth / 2f, sprite.FrameHeight), Color.White, 1f);
                return;
            }
            Vector2 tip = new Vector2(basePos.X, basePos.Y - 95 - bounce);
            Assets.FillRect(sb, tip.X - 4, tip.Y - 22, 8, 16, Color.Yellow);
            for (int i = 0; i < 10; i++)
                Assets.FillRect(sb, tip.X - (10 - i), tip.Y - 6 + i, (10 - i) * 2, 1, Color.Yellow);
        }
    }

    /// <summary>Nubes de fondo (Cloud del original), procedurales.</summary>
    public class Cloud : IEffect
    {
        private Vector2 pos;
        private readonly float speed, size;
        private readonly float worldWidth;
        private readonly Sprite sprite = new Sprite(Sprites.Clouds);

        public Cloud(float worldWidth, float worldHeight)
        {
            this.worldWidth = worldWidth;
            pos = new Vector2(Utilities.Random(0, (int)worldWidth), Utilities.Random(0, (int)(worldHeight * 0.55f)));
            speed = 0.2f + (float)Utilities.Rng.NextDouble() * 0.5f;
            size = 40 + Utilities.Random(0, 50);
            sprite.SetCurrentFrame(Utilities.Random(0, sprite.TotalFrames - 1));
        }

        public bool Finished { get { return false; } }

        public void Update()
        {
            pos.X += speed;
            if (pos.X > worldWidth + 200) pos.X = -200;
        }

        public void Draw(SpriteBatch sb)
        {
            if (sprite.HasTexture)
            {
                sprite.Draw(sb, pos, SpriteEffects.None, 0f, new Vector2(sprite.FrameWidth / 2f, sprite.FrameHeight / 2f),
                    Color.White * 0.92f, size / 64f);
                return;
            }
            Color c = new Color(255, 255, 255, 190);
            Assets.FillCircle(sb, pos, size, c);
            Assets.FillCircle(sb, pos + new Vector2(size * 0.9f, size * 0.2f), size * 0.8f, c);
            Assets.FillCircle(sb, pos + new Vector2(-size * 0.9f, size * 0.25f), size * 0.7f, c);
        }
    }

    /// <summary>Port de Effects.explosion.</summary>
    public static class Effects
    {
        public static ParticleEffect Explosion(GameSession game, Vector2 epicenterMeters, float explosionRadiusPx,
            float effectedRadiusMeters, float explosiveForce, float maxDamage, Worm cause, string soundName)
        {
            float posX = Physics.MetersToPixels(epicenterMeters.X);
            float posY = Physics.MetersToPixels(epicenterMeters.Y);

            game.Terrain.AddToDeformBatch(posX, posY, explosionRadiusPx);

            Physics.ApplyToNearbyObjects(epicenterMeters, effectedRadiusMeters, delegate(Fixture fixture, Vector2 epicenter)
            {
                Worm worm = fixture.Body.UserData as Worm;
                if (worm == null || fixture.Body.BodyType == BodyType.Static) return;

                // Nota: igual que en el original, un gusano tiene 2 fixtures (cuerpo + sensor del pie)
                // y ambos entran en la consulta, por lo que el efecto se aplica por fixture.
                Vector2 direction = fixture.Body.Position - epicenter;
                float diff = effectedRadiusMeters - direction.Length();
                if (diff < 0) diff = 0;
                float distanceFactor = diff / effectedRadiusMeters;

                worm.Hit(maxDamage * distanceFactor, cause);

                Vector2 force = Vector2.Zero;
                if (direction.LengthSquared() > 1e-6f)
                {
                    direction.Normalize();
                    force = direction * (explosiveForce * distanceFactor);
                }
                if (worm.IsDead) { force.X = 0; force.Y /= 10f; }

                fixture.Body.ApplyLinearImpulse(force);
                worm.SyncVelocity(); // el impulso de la explosion no cuenta como dano por caida
            });

            ParticleEffect anim = new ParticleEffect(posX, posY, explosionRadiusPx * 1.1f);
            game.ParticleEffects.Add(anim);
            if (soundName == null) soundName = "explosion" + Utilities.Random(1, 3);
            Assets.GetSound(soundName).Play();
            return anim;
        }
    }
}
