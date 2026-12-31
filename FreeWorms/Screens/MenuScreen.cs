using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace WormsMonoGame
{
    /// <summary>Clase base de las pantallas de menu: lista de entradas, navegacion y titulo.</summary>
    public abstract class MenuScreen : GameScreen
    {
        public const int EntryScale = 3;

        private readonly List<MenuEntry> menuEntries = new List<MenuEntry>();
        private int selectedEntry;
        private readonly string menuTitle;

        protected string MenuSubtitle;
        protected string FooterHint;
        protected int TitleScale = 6;
        protected float FirstEntryY = 0.36f; // fraccion de la altura (virtual) de la ventana

        protected IList<MenuEntry> MenuEntries { get { return menuEntries; } }

        protected MenuScreen(string menuTitle)
        {
            this.menuTitle = menuTitle;
            TransitionOnTime = TimeSpan.FromSeconds(0.5);
            TransitionOffTime = TimeSpan.FromSeconds(0.5);
        }

        public override void HandleInput(InputState input)
        {
            if (menuEntries.Count > 0)
            {
                if (input.IsMenuUp())
                {
                    Assets.GetSound("menu_move").Play(0.6f);
                    selectedEntry--;
                    if (selectedEntry < 0) selectedEntry = menuEntries.Count - 1;
                }
                if (input.IsMenuDown())
                {
                    Assets.GetSound("menu_move").Play(0.6f);
                    selectedEntry++;
                    if (selectedEntry >= menuEntries.Count) selectedEntry = 0;
                }
                if (input.IsMenuLeft() && menuEntries[selectedEntry].OnLeftRight(-1))
                    Assets.GetSound("menu_move").Play(0.6f);
                if (input.IsMenuRight() && menuEntries[selectedEntry].OnLeftRight(1))
                    Assets.GetSound("menu_move").Play(0.6f);

                if (input.IsMenuSelect())
                {
                    Assets.GetSound("menu_select").Play(0.7f);
                    OnSelectEntry(selectedEntry);
                    return;
                }
            }
            if (input.IsMenuCancel())
            {
                Assets.GetSound("menu_back").Play(0.6f);
                OnCancel();
            }
        }

        protected virtual void OnSelectEntry(int entryIndex) { menuEntries[entryIndex].OnSelectEntry(); }
        protected virtual void OnCancel() { ExitScreen(); }
        protected void OnCancel(object sender, EventArgs e) { OnCancel(); }

        public override void Update(GameTime gameTime, bool otherScreenHasFocus, bool coveredByOtherScreen)
        {
            base.Update(gameTime, otherScreenHasFocus, coveredByOtherScreen);
            for (int i = 0; i < menuEntries.Count; i++)
                menuEntries[i].Update(this, IsActive && i == selectedEntry, gameTime);
        }

        public override void Draw(GameTime gameTime)
        {
            // Un submenu encima ya ocupa la pantalla: no se dibujan dos menus a la vez
            if (ScreenManager.IsCoveredByAnotherMenu(this)) return;

            SpriteBatch sb = ScreenManager.SpriteBatch;
            int vw = ScreenManager.ViewWidth, vh = ScreenManager.ViewHeight;

            if (IsPopup) ScreenManager.FadeBackBufferToBlack(TransitionAlpha * 2f / 3f);

            float transitionOffset = (float)Math.Pow(TransitionPosition, 2);

            sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp, null, null, null, ScreenManager.UiMatrix);

            // Entradas: centradas, deslizando desde la izquierda al entrar y hacia la derecha al salir
            float y = vh * FirstEntryY;
            for (int i = 0; i < menuEntries.Count; i++)
            {
                MenuEntry entry = menuEntries[i];
                float x = vw / 2f - entry.GetWidth(this) / 2f;
                if (ScreenState == ScreenState.TransitionOn) x -= transitionOffset * 256;
                else x += transitionOffset * 512;

                entry.Draw(this, new Vector2(x, y), IsActive && i == selectedEntry, gameTime);
                y += entry.GetHeight(this) + 26;
            }

            // Titulo
            Vector2 titleCenter = new Vector2(vw / 2f, 60 + 7 * TitleScale / 2f - transitionOffset * 100);
            PixelFont.DrawCentered(sb, menuTitle, titleCenter + new Vector2(TitleScale, TitleScale), Color.Black * (0.55f * TransitionAlpha), TitleScale);
            PixelFont.DrawCentered(sb, menuTitle, titleCenter, new Color(255, 170, 20) * TransitionAlpha, TitleScale);

            if (MenuSubtitle != null)
            {
                Vector2 subCenter = new Vector2(titleCenter.X, titleCenter.Y + 7 * TitleScale / 2f + 26);
                PixelFont.DrawCentered(sb, MenuSubtitle, subCenter + new Vector2(2, 2), Color.Black * (0.55f * TransitionAlpha), 2);
                PixelFont.DrawCentered(sb, MenuSubtitle, subCenter, Color.White * TransitionAlpha, 2);
            }

            if (FooterHint != null)
            {
                Vector2 f = new Vector2(vw / 2f, vh - 26);
                PixelFont.DrawCentered(sb, FooterHint, f + new Vector2(1, 1), Color.Black * (0.6f * TransitionAlpha), 2);
                PixelFont.DrawCentered(sb, FooterHint, f, new Color(255, 255, 255, 220) * TransitionAlpha, 2);
            }

            sb.End();
        }
    }
}
