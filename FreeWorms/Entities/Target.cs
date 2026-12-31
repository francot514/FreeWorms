using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace WormsMonoGame
{
    /// <summary>Port de Target.ts: direccion de apuntado y mira.</summary>
    public class Target
    {
        private readonly Worm worm;
        private readonly float rotationRate = 4f;
        private int direction;
        private readonly Sprite crosshair = new Sprite(Sprites.Crosshair);
        public Vector2 Direction = new Vector2(1f, 0f);

        public Target(Worm worm)
        {
            this.worm = worm;
            direction = worm.Direction;
        }

        public void ChangeDirection(int dir)
        {
            float currentAngle;
            if (dir == Worm.DirLeft && direction != dir)
            {
                direction = dir;
                currentAngle = Utilities.ToDegrees(Utilities.ToRadians(180) - Utilities.VectorToAngle(Direction));
                Direction = Utilities.AngleToVector(Utilities.ToRadians(currentAngle));
            }
            else if (dir == Worm.DirRight && direction != dir)
            {
                direction = dir;
                currentAngle = Utilities.ToDegrees(Utilities.ToRadians(-180) - Utilities.VectorToAngle(Direction));
                Direction = Utilities.AngleToVector(Utilities.ToRadians(currentAngle));
            }
        }

        public void Aim(float upOrDown)
        {
            upOrDown *= worm.Direction;
            float currentAngle = Utilities.ToDegrees(
                Utilities.ToRadians(rotationRate * upOrDown) + Utilities.VectorToAngle(Direction));

            if (direction == Worm.DirRight)
            {
                if (currentAngle > -90 && currentAngle < 90)
                    Direction = Utilities.AngleToVector(Utilities.ToRadians(currentAngle));
            }
            else
            {
                if (currentAngle > 90 || currentAngle < -90)
                    Direction = Utilities.AngleToVector(Utilities.ToRadians(currentAngle));
            }
        }

        public void Draw(SpriteBatch sb)
        {
            if (!worm.IsActiveWorm() || !worm.GetWeapon().RequiresAiming) return;
            Vector2 feet = Physics.VectorMetersToPixels(worm.Body.Position);
            Vector2 center = feet + new Vector2(0, -worm.RadiusPx);
            Vector2 p = center + Direction * 95f;

            Assets.DrawLine(sb, center + Direction * 40f, p - Direction * 16f, new Color(255, 255, 255, 110), 1);
            if (crosshair.HasTexture)
            {
                // Late suavemente para que se vea mejor
                float pulse = 1f + 0.06f * (float)Math.Sin(Clock.TotalMs * 0.008);
                crosshair.Draw(sb, p, Microsoft.Xna.Framework.Graphics.SpriteEffects.None, 0f,
                    new Vector2(crosshair.FrameWidth / 2f, crosshair.FrameHeight / 2f), Color.White, pulse);
            }
            else
            {
                Color c = new Color(230, 40, 40);
                Assets.FillRect(sb, p.X - 12, p.Y - 1, 24, 3, c);
                Assets.FillRect(sb, p.X - 1, p.Y - 12, 3, 24, c);
            }
        }
    }
}
