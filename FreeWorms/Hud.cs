using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace WormsMonoGame
{
    /// <summary>
    /// Sustituye a los menus HTML del original (HealthMenu, WeaponsMenu, CountDownTimer, Notify)
    /// por una interfaz dibujada con primitivas.
    /// </summary>
    public class Hud
    {
        private class Message { public string Text; public double RemainingMs; }
        private readonly List<Message> messages = new List<Message>();
        private readonly Sprite icons = new Sprite(Sprites.WeaponIcons);
        private static readonly string[] KeyLabels = { "1", "2", "3", "4", "5", "6", "7", "8", "9", "0", "-" };

        public void Notify(string text, double ms)
        {
            messages.Clear();
            messages.Add(new Message { Text = text, RemainingMs = ms });
        }

        public void Update()
        {
            for (int i = messages.Count - 1; i >= 0; i--)
            {
                messages[i].RemainingMs -= Clock.DeltaMs;
                if (messages[i].RemainingMs <= 0) messages.RemoveAt(i);
            }
        }

        public void Draw(SpriteBatch sb, GameSession game, int viewW, int viewH)
        {
            // Temporizador de turno
            int secs = game.SecondsLeft;
            Color timerBg = secs < Settings.TurnTimeWarning ? new Color(200, 0, 0) : Color.Black;
            Rectangle tr = new Rectangle(viewW / 2 - 30, 10, 60, 40);
            Assets.FillRect(sb, tr, timerBg);
            Assets.DrawRectOutline(sb, tr, Color.White);
            PixelFont.DrawCentered(sb, secs.ToString(), new Vector2(tr.Center.X, tr.Center.Y), Color.White, 4);

            // Barras de salud por equipo (arriba a la derecha)
            int y = 10;
            for (int i = 0; i < game.Players.Count; i++)
            {
                Team t = game.Players[i].Team;
                bool current = game.State.GetCurrentPlayer() == game.Players[i];
                Rectangle box = new Rectangle(viewW - 230, y, 220, 26);
                Assets.FillRect(sb, box, new Color(0, 0, 0, 160));
                Assets.DrawRectOutline(sb, box, current ? Color.Yellow : new Color(238, 238, 238));
                float pct = MathHelper.Clamp(t.GetPercentageHealth() / 80f, 0f, 1f);
                Assets.FillRect(sb, box.X + 4, box.Y + 15, (box.Width - 8) * pct, 7, t.Color);
                PixelFont.Draw(sb, t.Name, new Vector2(box.X + 6, box.Y + 4), Color.White, 1);
                y += 32;
            }

            // Lista de armas del jugador actual (abajo a la izquierda)
            Team team = game.State.GetCurrentPlayer().Team;
            List<BaseWeapon> weapons = team.WeaponManager.Weapons;
            int rowH = 30;
            int wy = viewH - 18 - weapons.Count * rowH;
            for (int i = 0; i < weapons.Count; i++)
            {
                bool selected = i == team.WeaponManager.CurrentIndex;
                Rectangle r = new Rectangle(10, wy + i * rowH, 300, 28);
                Assets.FillRect(sb, r, selected ? new Color(255, 220, 0, 220) : new Color(0, 0, 0, 150));
                if (icons.HasTexture)
                    icons.DrawFrame(sb, i, new Vector2(r.X + 3, r.Y + 2), SpriteEffects.None, 0f, Vector2.Zero, Color.White, 0.75f);
                PixelFont.Draw(sb, (i < KeyLabels.Length ? KeyLabels[i] : "") + " " + weapons[i].Name + "  X" + weapons[i].Ammo,
                    new Vector2(r.X + 32, r.Y + 7), selected ? Color.Black : Color.White, 2);
            }

            // Mensajes
            for (int i = 0; i < messages.Count; i++)
                PixelFont.DrawLabel(sb, messages[i].Text, new Vector2(viewW / 2f, 90), Color.White, 3);

            // Ayuda de controles (opcion JUEGO > AYUDA EN PANTALLA)
            if (Settings.ShowHelp) PixelFont.Draw(sb, "A/D MOVER  W/S APUNTAR  ESPACIO SALTO  RETROCESO VOLTERETA  ENTER DISPARA (MANTENER)  1-9/0/-/TAB ARMA  FLECHAS CAMARA  ESC PAUSA",
                new Vector2(10, viewH - 14), new Color(255, 255, 255, 200), 1);
        }
    }
}
