using FarseerPhysics.Dynamics;
using Microsoft.Xna.Framework;

namespace WormsMonoGame
{
    /// <summary>Port de TerrainBoundary.ts: suelo, techo y paredes. Tocar el suelo (agua) mata al gusano.</summary>
    public class TerrainBoundary
    {
        public readonly float WorldWidth, WorldHeight;

        public TerrainBoundary(float worldWidth, float worldHeight)
        {
            WorldWidth = worldWidth;
            WorldHeight = worldHeight;

            float topY = Physics.PixelToMeters(worldHeight / 5f);
            float sidesX = Physics.PixelToMeters(worldWidth / 5f);
            float wM = Physics.PixelToMeters(worldWidth);
            float hM = Physics.PixelToMeters(worldHeight);

            // Suelo (marcado con this: al tocarlo el gusano muere)
            AddWall(new Vector2(wM / 2f, hM + 0.5f), wM + sidesX * 2, 1f, this);
            // Techo
            AddWall(new Vector2(wM / 2f, -topY - 0.5f), wM + sidesX * 2, 1f, null);
            // Izquierda
            AddWall(new Vector2(-sidesX - 0.5f, hM / 2f), 1f, hM + topY * 2, null);
            // Derecha
            AddWall(new Vector2(wM + sidesX + 0.5f, hM / 2f), 1f, hM + topY * 2, null);
        }

        private static void AddWall(Vector2 center, float w, float h, object userData)
        {
            Body body = Physics.CreateBody(center, BodyType.Static, userData);
            Fixture f = Physics.AddBox(body, w, h, 1f, Vector2.Zero);
            f.Friction = 1f;
            f.Restitution = 0f;
        }
    }
}
