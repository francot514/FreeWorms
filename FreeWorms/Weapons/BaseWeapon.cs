using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace WormsMonoGame
{
    /// <summary>Port de BaseWeapon.ts.</summary>
    public abstract class BaseWeapon
    {
        public int Ammo;
        public string Name;
        public bool RequiresAiming = true;
        public Worm Worm;
        public readonly ForceIndicator ForceIndicator = new ForceIndicator(0);

        // Arma dibujada en la mano del gusano mientras apunta
        public Sprite HeldSprite;
        public Vector2 HeldOrigin;          // punto de agarre dentro del sprite (px)
        public bool HeldWhileActive;        // true: sigue visible mientras dispara (escopeta)
        protected bool isActive;

        protected BaseWeapon(string name, int ammo)
        {
            Name = name;
            Ammo = ammo;
        }

        /// <summary>True mientras el arma toma el control del gusano (jetpack, cuerda, taladro...): se ignoran caminar/saltar/apuntar.</summary>
        public virtual bool BlocksWormControl { get { return false; } }
        /// <summary>True si solo debe disparar al PULSAR la tecla (no mientras se mantiene).</summary>
        public virtual bool TriggerOnPress { get { return false; } }
        /// <summary>True si se desactiva sola al terminar el turno.</summary>
        public virtual bool DeactivateOnTurnEnd { get { return false; } }

        public bool IsActive { get { return isActive; } }
        public virtual void SetIsActive(bool v) { isActive = v; }
        public virtual void Deactivate() { }

        public virtual void Activate(Worm worm)
        {
            SetIsActive(true);
            Ammo--;
            Worm = worm;
        }

        public virtual void Update() { }
        public virtual void Draw(SpriteBatch sb) { }
    }

    /// <summary>Port de ForceIndicator.ts: barra de fuerza al mantener pulsado el disparo.</summary>
    public class ForceIndicator
    {
        private float forcePercentage = 1f;
        private float forceMax;
        private int lastTickStep;

        public ForceIndicator(float maxForce) { forceMax = maxForce; }

        public bool IsRequired() { return forceMax != 0; }
        public bool IsCharging() { return forcePercentage > 1; }
        public void SetMaxForce(float f) { forceMax = f; }
        public float GetForce() { return (forcePercentage / 100f) * forceMax; }

        /// <summary>Devuelve true cuando llega al 100 %.</summary>
        public bool Charge(float rate)
        {
            if (!IsRequired()) return false;
            forcePercentage += rate;
            int step = (int)(forcePercentage / 8f);   // un "tic" cada 8 %, no en cada frame
            if (step != lastTickStep)
            {
                lastTickStep = step;
                Assets.GetSound("power_charge").Play(0.35f);
            }
            if (forcePercentage > 100)
            {
                forcePercentage = 100;
                return true;
            }
            return false;
        }

        public void Reset()
        {
            if (IsRequired() && forcePercentage > 1)
            {
                forcePercentage = 1;
                lastTickStep = 0;
                Assets.GetSound("power_release").Play();
            }
        }

        public void Draw(SpriteBatch sb, Worm worm)
        {
            if (!IsCharging() || !IsRequired()) return;
            Vector2 center = Physics.VectorMetersToPixels(worm.Body.Position) + new Vector2(0, -worm.RadiusPx);
            Vector2 dir = worm.Target.Direction;
            // Puntos que crecen y cambian de rojo a verde segun la fuerza
            int dots = (int)(forcePercentage / 100f * 12f);
            for (int i = 1; i <= dots; i++)
            {
                float t = i / 12f;
                Color c = Color.Lerp(Color.Yellow, Color.Red, t);
                Assets.FillCircle(sb, center + dir * (20 + i * 7), 2 + t * 4, c);
            }
        }
    }
}
