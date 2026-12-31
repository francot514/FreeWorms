using Microsoft.Xna.Framework;

namespace WormsMonoGame
{
    /// <summary>Port de RayWeapon.ts: base de las armas que disparan un rayo instantaneo (escopeta, minigun).</summary>
    public abstract class RayWeapon : BaseWeapon
    {
        protected float damageToTerrainRadius = 30; // px
        protected float damageToWorm = 10;
        protected float forceScaler = 40;

        protected RayWeapon(string name, int ammo) : base(name, ammo) { }

        /// <summary>Rayo desde el pecho del gusano en la direccion de la mira. Ignora al propio gusano.</summary>
        protected bool CastRay(out Vector2 hit)
        {
            Vector2 origin = Worm.Body.Position + new Vector2(0, -Worm.RadiusMeters);
            return Physics.ShotRay(origin, Worm.Target.Direction, Worm.Body, out hit);
        }

        /// <summary>Posicion (px) de la mano del gusano, donde se dibuja el arma sostenida.</summary>
        protected Vector2 HandPosition()
        {
            return Worm.PositionPx + new Vector2(Worm.Direction * 7f, -Worm.RadiusPx * 0.8f);
        }
    }
}
