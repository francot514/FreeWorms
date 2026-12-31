using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace WormsMonoGame
{
    /// <summary>Una linea seleccionable de un MenuScreen.</summary>
    public class MenuEntry
    {
        private float selectionFade;

        public string Text { get; set; }
        public event EventHandler Selected;

        public MenuEntry(string text) { Text = text; }

        protected internal virtual void OnSelectEntry()
        {
            if (Selected != null) Selected(this, EventArgs.Empty);
        }

        /// <summary>Flecha izquierda/derecha sobre la entrada. Devuelve true si la entrada la uso.</summary>
        protected internal virtual bool OnLeftRight(int direction) { return false; }

        public virtual void Update(MenuScreen screen, bool isSelected, GameTime gameTime)
        {
            float fadeSpeed = (float)gameTime.ElapsedGameTime.TotalSeconds * 4f;
            selectionFade = isSelected ? Math.Min(selectionFade + fadeSpeed, 1f) : Math.Max(selectionFade - fadeSpeed, 0f);
        }

        /// <param name="position">Esquina superior izquierda del texto.</param>
        public virtual void Draw(MenuScreen screen, Vector2 position, bool isSelected, GameTime gameTime)
        {
            SpriteBatch sb = screen.ScreenManager.SpriteBatch;
            int scale = MenuScreen.EntryScale;

            // Color pulsante para la entrada seleccionada
            float pulse = (float)Math.Sin(gameTime.TotalGameTime.TotalSeconds * 6) * 0.5f + 0.5f;
            Color color = isSelected
                ? Color.Lerp(new Color(255, 220, 0), Color.White, pulse * 0.35f)
                : new Color(235, 235, 235);
            color *= screen.TransitionAlpha;

            if (selectionFade > 0)
            {
                Rectangle bar = new Rectangle((int)position.X - 24, (int)position.Y - 8, GetWidth(screen) + 48, GetHeight(screen) + 16);
                Assets.FillRect(sb, bar, new Color(255, 220, 0) * (0.18f * selectionFade * screen.TransitionAlpha));
                Assets.DrawRectOutline(sb, bar, new Color(255, 220, 0) * (0.6f * selectionFade * screen.TransitionAlpha));
            }

            PixelFont.Draw(sb, Text, position + new Vector2(3, 3), Color.Black * (0.6f * screen.TransitionAlpha), scale); // sombra
            PixelFont.Draw(sb, Text, position, color, scale);
        }

        public virtual int GetHeight(MenuScreen screen) { return 7 * MenuScreen.EntryScale; }
        public virtual int GetWidth(MenuScreen screen) { return PixelFont.Measure(Text, MenuScreen.EntryScale); }
    }
}
