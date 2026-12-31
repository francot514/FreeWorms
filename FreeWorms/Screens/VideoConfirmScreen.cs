using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace WormsMonoGame
{
    /// <summary>
    /// Tras cambiar el modo/resolucion de pantalla: pide confirmar y, si no se responde en 10 s
    /// (por ejemplo porque la imagen no se ve), revierte solo.
    /// </summary>
    public class VideoConfirmScreen : GameScreen
    {
        private const double TimeoutMs = 10000;
        private double remainingMs = TimeoutMs;
        private bool done;
        private readonly Action onKeep, onRevert;

        public VideoConfirmScreen(Action onKeep, Action onRevert)
        {
            this.onKeep = onKeep;
            this.onRevert = onRevert;
            IsPopup = true;
            TransitionOnTime = TimeSpan.FromSeconds(0.2);
            TransitionOffTime = TimeSpan.FromSeconds(0.2);
        }

        public override void Update(GameTime gameTime, bool otherScreenHasFocus, bool coveredByOtherScreen)
        {
            base.Update(gameTime, otherScreenHasFocus, coveredByOtherScreen);
            if (done) return;
            remainingMs -= gameTime.ElapsedGameTime.TotalMilliseconds;
            if (remainingMs <= 0) Finish(false);
        }

        public override void HandleInput(InputState input)
        {
            if (input.IsMenuSelect()) Finish(true);
            else if (input.IsMenuCancel()) Finish(false);
        }

        private void Finish(bool keep)
        {
            if (done) return;
            done = true;
            Assets.GetSound(keep ? "menu_select" : "menu_back").Play(0.7f);
            if (keep) onKeep(); else onRevert();
            ExitScreen();
        }

        public override void Draw(GameTime gameTime)
        {
            SpriteBatch sb = ScreenManager.SpriteBatch;
            int vw = ScreenManager.ViewWidth, vh = ScreenManager.ViewHeight;
            ScreenManager.FadeBackBufferToBlack(TransitionAlpha * 2f / 3f);

            string[] lines =
            {
                "CONSERVAR ESTA CONFIGURACION DE VIDEO?",
                "",
                "SE RESTAURARA LA ANTERIOR EN " + Math.Max(0, (int)Math.Ceiling(remainingMs / 1000.0)) + " S"
            };
            const int scale = 2;
            string usage = "ENTER: CONSERVAR    ESC: REVERTIR";
            int lineH = 7 * scale + 10, textW = PixelFont.Measure(lines[0], scale);
            int boxW = textW + 70, boxH = lines.Length * lineH + lineH + 90;
            Rectangle box = new Rectangle((vw - boxW) / 2, (vh - boxH) / 2, boxW, boxH);
            float a = TransitionAlpha;

            sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp, null, null, null, ScreenManager.UiMatrix);
            Assets.FillRect(sb, box, new Color(20, 14, 12) * (0.92f * a));
            Assets.DrawRectOutline(sb, box, Color.White * a);
            Assets.DrawRectOutline(sb, new Rectangle(box.X + 4, box.Y + 4, box.Width - 8, box.Height - 8), new Color(255, 170, 20) * a);

            float y = box.Y + 30;
            for (int i = 0; i < lines.Length; i++)
            {
                PixelFont.DrawCentered(sb, lines[i], new Vector2(vw / 2f, y + lineH / 2f), (i == 2 ? new Color(255, 120, 90) : Color.White) * a, scale);
                y += lineH;
            }
            PixelFont.DrawCentered(sb, usage, new Vector2(vw / 2f, y + 24 + lineH / 2f), new Color(255, 220, 0) * a, scale);
            sb.End();
        }
    }
}
