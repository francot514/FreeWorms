using System;
using FarseerPhysics.Dynamics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace WormsMonoGame
{
    /// <summary>
    /// Mina terrestre. En el repositorio original LandMine.ts estaba comentada y sin terminar
    /// (copiaba a la dinamita); aqui es una mina de verdad: se coloca, termina el turno y queda en el mapa.
    /// Tras armarse (2.5 s) detona 0.7 s despues de que un gusano se acerque.
    /// </summary>
    public class LandMine : BaseWeapon
    {
        public LandMine(int ammo) : base("Land Mine", ammo)
        {
            RequiresAiming = false;
        }

        public override bool TriggerOnPress { get { return true; } }

        public override void Activate(Worm worm)
        {
            if (Ammo <= 0) { Assets.GetSound("empty").Play(); return; }

            Ammo--;
            Worm = worm;
            Vector2 pos = worm.Body.Position + new Vector2(worm.Direction * 1.0f, -worm.RadiusMeters);
            worm.Game.Mines.Add(new PlacedMine(worm.Game, worm, pos));
            Assets.GetSound("mine_place").Play();
            worm.Game.State.TriggerNextTurn();   // colocar la mina termina el turno
        }
    }

    /// <summary>Mina ya colocada en el mapa (independiente del arma que la puso).</summary>
    public class PlacedMine
    {
        private const float TriggerRadius = 2.0f;   // m
        private readonly GameSession game;
        private readonly Worm owner;
        private readonly Body body;
        private readonly Sprite sprite = new Sprite(Sprites.Landmine);
        private readonly GameTimer armTimer = new GameTimer(2500);
        private readonly GameTimer fuse = new GameTimer(700);
        private double beepMs;
        private bool armed, triggered;
        private bool ownerHasLeft;   // el dueno no la activa hasta que se aleje una vez (la coloca a su lado)

        public bool Removed;

        public PlacedMine(GameSession game, Worm owner, Vector2 positionMeters)
        {
            this.game = game;
            this.owner = owner;

            body = Physics.CreateBody(positionMeters, BodyType.Dynamic, this);
            FarseerPhysics.Dynamics.Fixture f = Physics.AddCircle(body, 0.3f, 20f, Vector2.Zero);
            f.Friction = 2f;
            f.Restitution = 0.1f;
            Physics.AddToFastAccess(body);
        }

        public void Update()
        {
            if (Removed) return;

            if (!armed)
            {
                armTimer.Update();
                sprite.SetCurrentFrame(((int)(armTimer.Delta / 400)) % 2);   // parpadeo lento mientras se arma
                if (armTimer.HasTimePeriodPassed(false))
                {
                    armed = true;
                    Assets.GetSound("mine_arm").Play(0.6f);
                }
                return;
            }

            if (!triggered)
            {
                sprite.SetCurrentFrame(Clock.TotalMs % 1200 < 140 ? 0 : 1);   // destello ocasional
                for (int i = 0; i < game.WormManager.AllWorms.Count; i++)
                {
                    Worm w = game.WormManager.AllWorms[i];
                    if (w.IsDead) continue;
                    Vector2 chest = w.Body.Position + new Vector2(0, -w.RadiusMeters);
                    float d = (chest - body.Position).Length();

                    if (w == owner && !ownerHasLeft)
                    {
                        if (d > TriggerRadius + 0.5f) ownerHasLeft = true;
                        continue;
                    }
                    if (d < TriggerRadius)
                    {
                        triggered = true;
                        fuse.Reset();
                        break;
                    }
                }
                return;
            }

            // Cuenta atras: parpadeo rapido y pitidos
            fuse.Update();
            sprite.SetCurrentFrame(((int)(fuse.Delta / 90)) % 2);
            beepMs -= Clock.DeltaMs;
            if (beepMs <= 0)
            {
                beepMs = 180;
                Assets.GetSound("mine_tick").Play(0.6f);
            }
            if (fuse.HasTimePeriodPassed(false)) Explode();
        }

        private void Explode()
        {
            Removed = true;
            Vector2 pos = body.Position;
            Physics.DestroyBody(body);
            Effects.Explosion(game, pos, 100f, Physics.PixelToMeters(180f), 95f, 30f, owner, null);
        }

        public void Draw(SpriteBatch sb)
        {
            if (Removed) return;
            Vector2 p = Physics.VectorMetersToPixels(body.Position);
            if (sprite.HasTexture)
                sprite.Draw(sb, p, SpriteEffects.None, 0f, new Vector2(sprite.FrameWidth / 2f, sprite.FrameHeight - 2f), Color.White, 1f);
            else
                Assets.FillCircle(sb, p, 8, new Color(90, 100, 80));
        }
    }
}
