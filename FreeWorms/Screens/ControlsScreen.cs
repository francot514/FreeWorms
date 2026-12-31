using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace WormsMonoGame
{
    /// <summary>Pantalla emergente con la ayuda de controles.</summary>
    public class ControlsScreen : GameScreen
    {
        private static readonly string[] Lines =
        {
            "A / D: MOVER",
            "W / S: APUNTAR",
            "ESPACIO: SALTAR",
            "RETROCESO: VOLTERETA",
            "ENTER: MANTENER PARA CARGAR, SOLTAR PARA DISPARAR",
            "1-9, 0, - O TAB: CAMBIAR DE ARMA",
            "JETPACK: ENTER PONER/QUITAR, W/A/D PROPULSAR",
            "CUERDA: ENTER DISPARAR/SOLTAR, W/S ACORTAR/ALARGAR, A/D BALANCEAR",
            "TALADRO/SOPLETE: ENTER PARA ACTIVAR (SOPLETE AVANZA SOLO)",
            "MINA: ENTER LA COLOCA Y TERMINA EL TURNO",
            "FLECHAS: MOVER LA CAMARA",
            "ESC: PAUSA      M: SONIDO",
            "",
            "LOS DOS JUGADORES USAN EL MISMO TECLADO, POR TURNOS"
        };

        public ControlsScreen()
        {
            IsPopup = true;
            TransitionOnTime = TimeSpan.FromSeconds(0.25);
            TransitionOffTime = TimeSpan.FromSeconds(0.25);
        }

        public override void HandleInput(InputState input)
        {
            if (input.IsMenuSelect() || input.IsMenuCancel())
            {
                Assets.GetSound("menu_back").Play(0.6f);
                ExitScreen();
            }
        }

        public override void Draw(GameTime gameTime)
        {
            SpriteBatch sb = ScreenManager.SpriteBatch;
                        ScreenManager.FadeBackBufferToBlack(TransitionAlpha * 2f / 3f);

            const int scale = 2;
            int lineH = 7 * scale + 12;
            int textW = 0;
            foreach (string l in Lines) textW = Math.Max(textW, PixelFont.Measure(l, scale));
            int boxW = textW + 90, boxH = Lines.Length * lineH + 150;
            Rectangle box = new Rectangle((ScreenManager.ViewWidth - boxW) / 2, (ScreenManager.ViewHeight - boxH) / 2, boxW, boxH);
            float a = TransitionAlpha;

            sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp, null, null, null, ScreenManager.UiMatrix);
            Assets.FillRect(sb, box, new Color(20, 14, 12) * (0.92f * a));
            Assets.DrawRectOutline(sb, box, Color.White * a);
            Assets.DrawRectOutline(sb, new Rectangle(box.X + 4, box.Y + 4, box.Width - 8, box.Height - 8), new Color(255, 170, 20) * a);

            PixelFont.DrawCentered(sb, "CONTROLES", new Vector2(ScreenManager.ViewWidth / 2f, box.Y + 42), new Color(255, 170, 20) * a, 4);
            float y = box.Y + 90;
            foreach (string l in Lines)
            {
                PixelFont.DrawCentered(sb, l, new Vector2(ScreenManager.ViewWidth / 2f, y + lineH / 2f), Color.White * a, scale);
                y += lineH;
            }
            PixelFont.DrawCentered(sb, "ENTER O ESC: VOLVER", new Vector2(ScreenManager.ViewWidth / 2f, box.Bottom - 34), new Color(255, 220, 0) * a, scale);
            sb.End();
        }
    }
}
