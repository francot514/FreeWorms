using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace WormsMonoGame
{
    /// <summary>
    /// Port de Drill.ts: durante 5.2 s abre un agujero bajo los pies del gusano cada 450 ms,
    /// que cae por el. No termina el turno. El gusano no puede controlarse mientras taladra.
    /// </summary>
    public class Drill : BaseWeapon
    {
        protected readonly GameTimer useDuration;
        protected readonly GameTimer tick;
        protected float digRadius = 25;                 // px
        protected string loopSound = "drill_loop";
        protected readonly Sprite effectSprite;

        public Drill(int ammo) : this("Drill", ammo, 5200, 450, Sprites.DrillBit) { }

        protected Drill(string name, int ammo, double durationMs, double tickMs, SpriteDef effectDef) : base(name, ammo)
        {
            RequiresAiming = false;
            useDuration = new GameTimer(durationMs);
            tick = new GameTimer(tickMs);
            effectSprite = new Sprite(effectDef);
        }

        public override bool BlocksWormControl { get { return IsActive; } }
        public override bool TriggerOnPress { get { return true; } }
        public override bool DeactivateOnTurnEnd { get { return true; } }

        public override void Activate(Worm worm)
        {
            if (IsActive) return;
            if (Ammo <= 0) { Assets.GetSound("empty").Play(); return; }

            base.Activate(worm);
            useDuration.Reset();
            tick.Reset();
        }

        public override void Deactivate()
        {
            Assets.GetSound(loopSound).Stop();
            SetIsActive(false);
            base.Deactivate();
        }

        public override void Update()
        {
            if (!IsActive) return;
            if (Worm.IsDead || useDuration.HasTimePeriodPassed()) { Deactivate(); return; }

            Assets.GetSound(loopSound).PlayLoop(0.6f);
            useDuration.Update();
            tick.Update();
            effectSprite.Update();
            OnActiveFrame();

            if (tick.HasTimePeriodPassed()) DigStep();
        }

        protected virtual void OnActiveFrame() { }

        // El original deforma el terreno en la posicion del cuerpo (los pies)
        protected virtual void DigStep()
        {
            Vector2 feet = Worm.PositionPx;
            Worm.Game.Terrain.AddToDeformBatch(feet.X, feet.Y, digRadius);
        }

        public override void Draw(SpriteBatch sb)
        {
            if (!IsActive || Worm == null || !effectSprite.HasTexture) return;
            // Broca bajo los pies, girando
            effectSprite.Draw(sb, Worm.PositionPx + new Vector2(0, -4), SpriteEffects.None, 0f,
                new Vector2(effectSprite.FrameWidth / 2f, 0), Color.White, 1f);
        }
    }

    /// <summary>
    /// Soplete. En el repositorio original esta clase estaba comentada (heredaba de Drill sin terminar);
    /// aqui excava un tunel en la direccion de la mira mientras el gusano avanza.
    /// </summary>
    public class Blowtorch : Drill
    {
        public Blowtorch(int ammo) : base("Blowtorch", ammo, 4000, 250, Sprites.BlowtorchFlame)
        {
            RequiresAiming = true;
            digRadius = 22;
            loopSound = "blowtorch_loop";
            HeldSprite = new Sprite(Sprites.HeldBlowtorch);
            HeldOrigin = new Vector2(10, 8);
            HeldWhileActive = true;
        }

        // El gusano camina solo hacia donde mira mientras quema
        protected override void OnActiveFrame()
        {
            Worm.Walk(Worm.Direction);
        }

        protected override void DigStep()
        {
            Vector2 center = Worm.PositionPx + new Vector2(0, -Worm.RadiusPx);
            Vector2 p = center + Worm.Target.Direction * (Worm.RadiusPx + 14f);
            Worm.Game.Terrain.AddToDeformBatch(p.X, p.Y, digRadius);
        }

        public override void Draw(SpriteBatch sb)
        {
            if (!IsActive || Worm == null || !effectSprite.HasTexture) return;
            Vector2 hand = Worm.PositionPx + new Vector2(Worm.Direction * 7f, -Worm.RadiusPx * 0.8f);
            Vector2 dir = Worm.Target.Direction;
            SpriteEffects fx = Worm.Direction == Worm.DirLeft ? SpriteEffects.FlipVertically : SpriteEffects.None;
            // La llama sale de la boquilla (la antorcha mide 44 px con el agarre en x=10)
            effectSprite.Draw(sb, hand + dir * 34f, fx, Utilities.VectorToAngle(dir),
                new Vector2(0, effectSprite.FrameHeight / 2f), Color.White, 1f);
        }
    }
}
