using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;

namespace WormsMonoGame
{
    /// <summary>
    /// Port de AssetManager.ts. Carga PNG/WAV directamente desde disco (carpeta data/ junto al .exe),
    /// sin pasar por el Content Pipeline. Si un archivo no existe devuelve null / un Sound mudo
    /// y lo anota en Missing, para que el juego siga funcionando con graficos de reserva.
    /// </summary>
    public static class Assets
    {
        public static GraphicsDevice Device;
        public static Texture2D Pixel;
        public static readonly List<string> Missing = new List<string>();

        private static readonly Dictionary<string, Texture2D> textures = new Dictionary<string, Texture2D>();
        private static readonly Dictionary<string, Sound> sounds = new Dictionary<string, Sound>();
        private static readonly Dictionary<string, string> soundPaths = new Dictionary<string, string>();
        private static readonly Dictionary<int, Texture2D> circles = new Dictionary<int, Texture2D>();
        private static string root;

        public static void Init(GraphicsDevice device)
        {
            Device = device;
            root = AppDomain.CurrentDomain.BaseDirectory;
            Pixel = new Texture2D(device, 1, 1);
            Pixel.SetData(new Color[] { Color.White });

            string soundDir = Path.Combine(root, Path.Combine("data", "sounds"));
            if (Directory.Exists(soundDir))
            {
                foreach (string file in Directory.GetFiles(soundDir, "*.*", SearchOption.AllDirectories))
                {
                    string ext = Path.GetExtension(file).ToLowerInvariant();
                    if (ext == ".wav")
                        soundPaths[Path.GetFileNameWithoutExtension(file).ToLowerInvariant()] = file;
                }
            }
        }

        /// <summary>
        /// Carga de golpe todas las texturas registradas en Sprites y todos los WAV de data/sounds,
        /// para que no haya tirones al usarlos por primera vez durante la partida.
        /// </summary>
        public static void PreloadAll()
        {
            int spriteCount = Sprites.Count; // fuerza el registro de todas las definiciones
            for (int i = 0; i < SpriteDef.Registry.Count; i++)
            {
                SpriteDef d = SpriteDef.Registry[i];
                GetTexture(d.Path);
                if (d.OverlayPath != null) GetTexture(d.OverlayPath);
            }
            foreach (string key in new List<string>(soundPaths.Keys)) GetSound(key);

            Console.WriteLine("Assets: " + spriteCount + " sprites y " + soundPaths.Count + " sonidos cargados"
                + (Missing.Count > 0 ? "; faltan " + Missing.Count + ": " + string.Join(", ", Missing.ToArray()) : "."));
        }

        public static bool FileExists(string relativePath)
        {
            return File.Exists(Path.Combine(root, relativePath.Replace('/', Path.DirectorySeparatorChar)));
        }

        /// <summary>Ruta relativa tipo "data/images/levels/level2.png". Devuelve null si no existe.</summary>
        public static Texture2D GetTexture(string relativePath)
        {
            Texture2D tex;
            if (textures.TryGetValue(relativePath, out tex)) return tex;

            string full = Path.Combine(root, relativePath.Replace('/', Path.DirectorySeparatorChar));
            tex = null;
            if (File.Exists(full))
            {
                try
                {
                    using (FileStream fs = File.OpenRead(full))
                    {
                        tex = Texture2D.FromStream(Device, fs);
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine("No se pudo cargar " + relativePath + ": " + e.Message);
                }
            }
            if (tex == null) Missing.Add(relativePath);
            textures[relativePath] = tex;
            return tex;
        }

        public static Sound GetSound(string name)
        {
            string key = name.ToLowerInvariant();
            Sound s;
            if (sounds.TryGetValue(key, out s)) return s;

            string path;
            SoundEffect effect = null;
            if (soundPaths.TryGetValue(key, out path))
            {
                try
                {
                    using (FileStream fs = File.OpenRead(path))
                    {
                        effect = SoundEffect.FromStream(fs);
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine("No se pudo cargar el sonido " + name + ": " + e.Message);
                }
            }
            else
            {
                Missing.Add("data/sounds/" + name + ".wav");
            }
            s = new Sound(effect);
            sounds[key] = s;
            return s;
        }

        /// <summary>Elige al azar uno de los sonidos de la lista (pickRandomSound).</summary>
        public static Sound PickRandomSound(params string[] names)
        {
            return GetSound(names[Utilities.Random(0, names.Length - 1)]);
        }

        /// <summary>Circulo relleno generado por codigo (radio en pixeles). Se cachea por radio.</summary>
        public static Texture2D Circle(int radius)
        {
            if (radius < 1) radius = 1;
            Texture2D tex;
            if (circles.TryGetValue(radius, out tex)) return tex;

            int d = radius * 2;
            Color[] data = new Color[d * d];
            for (int y = 0; y < d; y++)
            {
                for (int x = 0; x < d; x++)
                {
                    float dx = x + 0.5f - radius, dy = y + 0.5f - radius;
                    data[y * d + x] = (dx * dx + dy * dy <= radius * radius) ? Color.White : Color.Transparent;
                }
            }
            tex = new Texture2D(Device, d, d);
            tex.SetData(data);
            circles[radius] = tex;
            return tex;
        }

        // ---------- Utilidades de dibujo con primitivas ----------

        public static void FillRect(SpriteBatch sb, Rectangle r, Color c)
        {
            sb.Draw(Pixel, r, c);
        }

        public static void FillRect(SpriteBatch sb, float x, float y, float w, float h, Color c)
        {
            sb.Draw(Pixel, new Rectangle((int)x, (int)y, (int)Math.Ceiling(w), (int)Math.Ceiling(h)), c);
        }

        public static void FillCircle(SpriteBatch sb, Vector2 center, float radius, Color c)
        {
            int r = Math.Max(1, (int)Math.Round(radius));
            sb.Draw(Circle(r), new Vector2(center.X - r, center.Y - r), c);
        }

        public static void DrawRectOutline(SpriteBatch sb, Rectangle r, Color c)
        {
            sb.Draw(Pixel, new Rectangle(r.X, r.Y, r.Width, 1), c);
            sb.Draw(Pixel, new Rectangle(r.X, r.Bottom - 1, r.Width, 1), c);
            sb.Draw(Pixel, new Rectangle(r.X, r.Y, 1, r.Height), c);
            sb.Draw(Pixel, new Rectangle(r.Right - 1, r.Y, 1, r.Height), c);
        }

        public static void DrawLine(SpriteBatch sb, Vector2 a, Vector2 b, Color c, float thickness)
        {
            Vector2 edge = b - a;
            float angle = (float)Math.Atan2(edge.Y, edge.X);
            sb.Draw(Pixel, a, null, c, angle, Vector2.Zero, new Vector2(edge.Length(), thickness), SpriteEffects.None, 0);
        }
    }

    /// <summary>Port de Sound.ts. Un sonido ausente es un objeto nulo que no hace nada.</summary>
    public class Sound
    {
        private readonly SoundEffect effect;
        private SoundEffectInstance loop;

        public Sound(SoundEffect effect) { this.effect = effect; }

        public void Play() { Play(1f); }

        public void Play(float volume)
        {
            if (effect == null || !Settings.Sound) return;
            try { effect.Play(MathHelper.Clamp(volume, 0f, 1f), 0f, 0f); }
            catch (Exception) { }
        }

        public void PlayLoop(float volume)
        {
            if (effect == null || !Settings.Sound) return;
            try
            {
                if (loop == null) { loop = effect.CreateInstance(); loop.IsLooped = true; }
                loop.Volume = MathHelper.Clamp(volume, 0f, 1f);
                if (loop.State != SoundState.Playing) loop.Play();
            }
            catch (Exception) { }
        }

        public void Stop()
        {
            if (loop != null) { try { loop.Stop(); } catch (Exception) { } }
        }
    }
}
