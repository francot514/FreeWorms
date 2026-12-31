using System;
using System.Collections.Generic;
using FarseerPhysics.Dynamics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace WormsMonoGame
{
    /// <summary>Marca de userData para los bloques estaticos del terreno.</summary>
    public class TerrainBlock
    {
        public int X0, X1;      // rango en pixeles locales del terreno (inclusive)
        public Body Body;
    }

    /// <summary>
    /// Port de Terrain.ts. La imagen del mapa (reescalada x1.5, como el original) se mantiene como
    /// un arreglo de pixeles en CPU. Cada banda horizontal de 5 px se convierte en bloques estaticos
    /// por cada tramo continuo de pixeles opacos. Al explotar se borra un circulo y SOLO se
    /// regeneran los bloques de las bandas/tramos afectados.
    /// </summary>
    public class Terrain
    {
        public const int RectHeight = 5;
        public static readonly Vector2 Offset = new Vector2(2300, 1300);
        private const float ImageScale = 1.5f;

        private struct Deform { public float X, Y, Radius; }

        private readonly Texture2D texture;
        private readonly Color[] data;
        private readonly int width, height;
        private readonly Dictionary<int, List<TerrainBlock>> bands = new Dictionary<int, List<TerrainBlock>>();
        private readonly List<Deform> batch = new List<Deform>();
        private readonly Waves waves = new Waves();

        public readonly TerrainBoundary Boundary;
        public float WorldWidth { get { return Boundary.WorldWidth; } }
        public float WorldHeight { get { return Boundary.WorldHeight; } }
        public float SeaLevel { get { return Offset.Y + height; } }

        public Terrain(GraphicsDevice device, Texture2D source)
        {
            width = (int)(source.Width * ImageScale);
            height = (int)(source.Height * ImageScale);

            Color[] src = new Color[source.Width * source.Height];
            source.GetData(src);
            data = new Color[width * height];
            for (int y = 0; y < height; y++)
            {
                int sy = Math.Min(source.Height - 1, (int)(y / ImageScale));
                for (int x = 0; x < width; x++)
                {
                    int sx = Math.Min(source.Width - 1, (int)(x / ImageScale));
                    data[y * width + x] = src[sy * source.Width + sx];
                }
            }
            texture = new Texture2D(device, width, height);
            texture.SetData(data);

            // Igual que el original: el "mundo" es Offset + imagen + Offset horizontalmente.
            Boundary = new TerrainBoundary(Offset.X + width + Offset.X, Offset.Y + height + 100);

            int bandCount = (height + RectHeight - 1) / RectHeight;
            for (int b = 0; b < bandCount; b++) CreateBand(b, 0, width - 1);
        }

        private bool IsSolid(int x, int y)
        {
            if (x < 0 || y < 0 || x >= width || y >= height) return false;
            return data[y * width + x].A == 255;
        }

        // Crea los bloques de una banda entre x0 y x1 (pixeles locales).
        private void CreateBand(int band, int x0, int x1)
        {
            int sampleY = Math.Min(height - 1, band * RectHeight + RectHeight / 2);
            List<TerrainBlock> list;
            if (!bands.TryGetValue(band, out list)) { list = new List<TerrainBlock>(); bands[band] = list; }

            int runStart = -1;
            for (int x = x0; x <= x1 + 1; x++)
            {
                bool solid = x <= x1 && IsSolid(x, sampleY);
                if (solid)
                {
                    if (runStart < 0) runStart = x;
                }
                else if (runStart >= 0)
                {
                    int len = x - runStart;
                    if (len > 1) list.Add(MakeBlock(band, runStart, x - 1));
                    runStart = -1;
                }
            }
        }

        private TerrainBlock MakeBlock(int band, int xStart, int xEnd)
        {
            int len = xEnd - xStart + 1;
            Vector2 centerPx = new Vector2(xStart + len / 2f, band * RectHeight + RectHeight / 2f) + Offset;
            TerrainBlock block = new TerrainBlock { X0 = xStart, X1 = xEnd };
            Body body = Physics.CreateBody(Physics.VectorPixelToMeters(centerPx), BodyType.Static, block);
            Fixture f = Physics.AddBox(body, Physics.PixelToMeters(len), Physics.PixelToMeters(RectHeight), 1f, Vector2.Zero);
            f.Friction = 1f;
            f.Restitution = 0f;
            block.Body = body;
            return block;
        }

        // ---------- Deformacion ----------

        /// <summary>Coordenadas en pixeles de MUNDO.</summary>
        public void AddToDeformBatch(float worldX, float worldY, float radius)
        {
            batch.Add(new Deform { X = worldX - Offset.X, Y = worldY - Offset.Y, Radius = radius });
        }

        private void ApplyDeformBatch()
        {
            int minX = int.MaxValue, minY = int.MaxValue, maxX = int.MinValue, maxY = int.MinValue;

            // 1) Borrar pixeles
            for (int i = 0; i < batch.Count; i++)
            {
                Deform d = batch[i];
                int x0 = Math.Max(0, (int)(d.X - d.Radius)), x1 = Math.Min(width - 1, (int)(d.X + d.Radius));
                int y0 = Math.Max(0, (int)(d.Y - d.Radius)), y1 = Math.Min(height - 1, (int)(d.Y + d.Radius));
                float r2 = d.Radius * d.Radius;
                for (int y = y0; y <= y1; y++)
                {
                    for (int x = x0; x <= x1; x++)
                    {
                        float dx = x - d.X, dy = y - d.Y;
                        if (dx * dx + dy * dy <= r2) data[y * width + x] = Color.Transparent;
                    }
                }
                if (x0 < minX) minX = x0; if (y0 < minY) minY = y0;
                if (x1 > maxX) maxX = x1; if (y1 > maxY) maxY = y1;
            }
            if (minX > maxX || minY > maxY) { batch.Clear(); return; }

            // 2) Actualizar textura (solo la region modificada)
            int w = maxX - minX + 1, h = maxY - minY + 1;
            Color[] region = new Color[w * h];
            for (int y = 0; y < h; y++)
                Array.Copy(data, (minY + y) * width + minX, region, y * w, w);
            texture.SetData(0, new Rectangle(minX, minY, w, h), region, 0, region.Length);

            // 3) Regenerar la fisica de las bandas afectadas
            for (int i = 0; i < batch.Count; i++)
            {
                Deform d = batch[i];
                int bandFrom = Math.Max(0, (int)((d.Y - d.Radius) / RectHeight) - 1);
                int bandTo = Math.Min((height - 1) / RectHeight, (int)((d.Y + d.Radius) / RectHeight) + 1);
                int cx0 = (int)(d.X - d.Radius) - 1, cx1 = (int)(d.X + d.Radius) + 1;
                for (int b = bandFrom; b <= bandTo; b++) RebuildBand(b, cx0, cx1);
            }
            batch.Clear();
        }

        private void RebuildBand(int band, int cx0, int cx1)
        {
            List<TerrainBlock> list;
            if (!bands.TryGetValue(band, out list)) { list = new List<TerrainBlock>(); bands[band] = list; }

            int scanStart = Math.Max(0, cx0), scanEnd = Math.Min(width - 1, cx1);
            for (int i = list.Count - 1; i >= 0; i--)
            {
                TerrainBlock block = list[i];
                if (block.X1 >= cx0 && block.X0 <= cx1)
                {
                    if (block.X0 < scanStart) scanStart = block.X0;
                    if (block.X1 > scanEnd) scanEnd = block.X1;
                    Physics.DestroyBody(block.Body);
                    list.RemoveAt(i);
                }
            }
            if (scanStart <= scanEnd) CreateBand(band, scanStart, scanEnd);
        }

        public void Dispose()
        {
            texture.Dispose();
        }

        public void Update()
        {
            if (batch.Count > 0) ApplyDeformBatch();
            waves.Update();
        }

        // ---------- Dibujo (en coordenadas de mundo, con la matriz de camara activa) ----------

        public void DrawBackground(SpriteBatch sb, Camera cam, int viewW, int viewH)
        {
            waves.DrawSea(sb, cam, viewW, viewH, SeaLevel, WorldWidth, false);
        }

        public void Draw(SpriteBatch sb)
        {
            sb.Draw(texture, Offset, Color.White);
        }

        public void DrawForeground(SpriteBatch sb, Camera cam, int viewW, int viewH)
        {
            waves.DrawSea(sb, cam, viewW, viewH, SeaLevel, WorldWidth, true);
        }
    }
}
