using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace WormsMonoGame
{
    /// <summary>Definicion de una hoja de sprites (port de SpriteDefinition de SpriteDefinitions.ts).</summary>
    public class SpriteDef
    {
        /// <summary>Todas las definiciones creadas (para precargar sus texturas).</summary>
        public static readonly List<SpriteDef> Registry = new List<SpriteDef>();

        public readonly string Path;
        public readonly string Name;
        public readonly int FrameY;
        public readonly int FrameCount;
        public readonly int MsPerFrame;      // -1 = sin animacion
        public readonly string OverlayPath;  // capa opcional que se tine con un color (color de equipo)

        public SpriteDef(string path, string name, int frameY, int frameCount, int msPerFrame)
            : this(path, name, frameY, frameCount, msPerFrame, null) { }

        public SpriteDef(string path, string name, int frameY, int frameCount, int msPerFrame, string overlayPath)
        {
            Path = path; Name = name; FrameY = frameY; FrameCount = frameCount;
            MsPerFrame = msPerFrame; OverlayPath = overlayPath;
            Registry.Add(this);
        }
    }

    /// <summary>
    /// Port de Sprite.ts. Las hojas son tiras verticales: cada fotograma ocupa todo el ancho y
    /// altura = alto / frameCount. Se cargan como Texture2D. Si la imagen no existe, HasTexture es
    /// false y quien dibuja usa una figura de reserva.
    /// </summary>
    public class Sprite
    {
        private SpriteDef def;
        public Texture2D texture;
        public Texture2D overlay;
        public int frameHeight;
        public double accumulated;

        public float CurrentFrame;
        public bool Finished;
        public bool NoLoop;
        public bool Locked;
        public Action OnFinish;

        /// <summary>Color con el que se dibuja la capa overlay (p. ej. el color del equipo).</summary>
        public Color OverlayColor = Color.White;

        public Sprite(SpriteDef def) { SetDef(def, false, false); }

        public SpriteDef Def { get { return def; } }
        public bool HasTexture { get { return texture != null; } }
        public int FrameWidth { get { return texture != null ? texture.Width : 0; } }
        public int FrameHeight { get { return frameHeight; } }
        public int TotalFrames { get { return def.FrameCount; } }

        public void SetDef(SpriteDef newDef, bool lockSprite, bool noLoop)
        {
            if (newDef != def)
            {
                if (!Locked)
                {
                    NoLoop = noLoop;
                    Finished = false;
                    def = newDef;
                    CurrentFrame = newDef.FrameY;
                    accumulated = 0;
                    Locked = lockSprite;
                    texture = Assets.GetTexture(newDef.Path);
                    overlay = newDef.OverlayPath != null ? Assets.GetTexture(newDef.OverlayPath) : null;
                    frameHeight = (texture != null) ? texture.Height / Math.Max(1, newDef.FrameCount) : 0;
                }
            }
            if (def == newDef) Locked = lockSprite;
        }

        public void SetCurrentFrame(float frame)
        {
            if (frame >= 0 && frame < def.FrameCount) CurrentFrame = frame;
        }

        public void Update()
        {
            if (Finished || def.MsPerFrame <= 0) return;
            accumulated += Clock.DeltaMs;
            if (accumulated > def.MsPerFrame)
            {
                accumulated = 0;
                CurrentFrame += 1;
                if (CurrentFrame >= def.FrameCount)
                {
                    if (NoLoop)
                    {
                        CurrentFrame = def.FrameCount - 1;
                        Finished = true;
                        if (OnFinish != null)
                        {
                            Action cb = OnFinish;
                            OnFinish = null;
                            cb();
                        }
                        return;
                    }
                    CurrentFrame = def.FrameY;
                }
            }
        }

        public void Draw(SpriteBatch sb, Vector2 position, bool flipX)
        {
            Draw(sb, position, flipX ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0f, Vector2.Zero, Color.White, 1f);
        }

        public void Draw(SpriteBatch sb, Vector2 position, bool flipX, float rotation, Vector2 origin, Color tint)
        {
            Draw(sb, position, flipX ? SpriteEffects.FlipHorizontally : SpriteEffects.None, rotation, origin, tint, 1f);
        }

        /// <summary>Dibuja el fotograma actual (y la capa overlay tintada, si la hay).</summary>
        public void Draw(SpriteBatch sb, Vector2 position, SpriteEffects effects, float rotation, Vector2 origin, Color tint, float scale)
        {
            DrawFrame(sb, (int)Math.Floor(CurrentFrame), position, effects, rotation, origin, tint, scale);
        }

        public void DrawFrame(SpriteBatch sb, int frame, Vector2 position, SpriteEffects effects, float rotation, Vector2 origin, Color tint, float scale)
        {
            if (texture == null || frameHeight <= 0 || frame < 0 || frame >= def.FrameCount) return;
            Rectangle src = new Rectangle(0, frame * frameHeight, texture.Width, frameHeight);
            sb.Draw(texture, position, src, tint, rotation, origin, scale, effects, 0f);
            if (overlay != null)
                sb.Draw(overlay, position, src, OverlayColor, rotation, origin, scale, effects, 0f);
        }
    }
}
