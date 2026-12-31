using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace WormsMonoGame
{
    /// <summary>Cuadro de dialogo emergente de aceptar / cancelar. Admite saltos de linea con \n.</summary>
    public class MessageBoxScreen : GameScreen
    {
        private readonly string[] lines;
        private readonly bool includeUsageText;
        private const int Scale = 2;

        public event EventHandler Accepted;
        public event EventHandler Cancelled;

        public MessageBoxScreen(string message) : this(message, true) { }

        public MessageBoxScreen(string message, bool includeUsageText)
        {
            lines = message.Split('\n');
            this.includeUsageText = includeUsageText;
            IsPopup = true;
            TransitionOnTime = TimeSpan.FromSeconds(0.2);
            TransitionOffTime = TimeSpan.FromSeconds(0.2);
        }

        public override void HandleInput(InputState input)
        {
            if (input.IsMenuSelect())
            {
                Assets.GetSound("menu_select").Play(0.7f);
                if (Accepted != null) Accepted(this, EventArgs.Empty);
                ExitScreen();
            }
            else if (input.IsMenuCancel())
            {
                Assets.GetSound("menu_back").Play(0.6f);
                if (Cancelled != null) Cancelled(this, EventArgs.Empty);
                ExitScreen();
            }
        }

        public override void Draw(GameTime gameTime)
        {
            SpriteBatch sb = ScreenManager.SpriteBatch;
            
            ScreenManager.FadeBackBufferToBlack(TransitionAlpha * 2f / 3f);

            string usage = "ENTER: ACEPTAR    ESC: CANCELAR";
            int lineH = 7 * Scale + 10;
            int textW = 0;
            for (int i = 0; i < lines.Length; i++) textW = Math.Max(textW, PixelFont.Measure(lines[i], Scale));
            if (includeUsageText) textW = Math.Max(textW, PixelFont.Measure(usage, Scale));

            int boxW = textW + 70;
            int boxH = lines.Length * lineH + (includeUsageText ? lineH + 30 : 0) + 50;
            Rectangle box = new Rectangle((ScreenManager.ViewWidth - boxW) / 2, (ScreenManager.ViewHeight - boxH) / 2, boxW, boxH);

            float a = TransitionAlpha;
            sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp, null, null, null, ScreenManager.UiMatrix);
            Assets.FillRect(sb, box, new Color(20, 14, 12) * (0.92f * a));
            Assets.DrawRectOutline(sb, box, Color.White * a);
            Assets.DrawRectOutline(sb, new Rectangle(box.X + 4, box.Y + 4, box.Width - 8, box.Height - 8), new Color(255, 170, 20) * a);

            float y = box.Y + 28;
            for (int i = 0; i < lines.Length; i++)
            {
                PixelFont.DrawCentered(sb, lines[i], new Vector2(ScreenManager.ViewWidth / 2f, y + lineH / 2f), Color.White * a, Scale);
                y += lineH;
            }
            if (includeUsageText)
                PixelFont.DrawCentered(sb, usage, new Vector2(ScreenManager.ViewWidth / 2f, y + 20 + lineH / 2f), new Color(255, 220, 0) * a, Scale);
            sb.End();
        }
    }
}
