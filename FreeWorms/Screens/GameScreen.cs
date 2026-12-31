using System;
using Microsoft.Xna.Framework;

namespace WormsMonoGame
{
    /// <summary>Estado de transicion de una pantalla (igual que el ejemplo Game State Management).</summary>
    public enum ScreenState
    {
        TransitionOn,
        Active,
        TransitionOff,
        Hidden
    }

    /// <summary>
    /// Pantalla logica (menu, partida, pausa...). Gestionada por ScreenManager, que mantiene una pila
    /// de pantallas: solo la superior recibe input, y cada una gestiona sus propias transiciones.
    /// </summary>
    public abstract class GameScreen
    {
        private bool otherScreenHasFocus;
        private bool isExiting;
        private ScreenState screenState = ScreenState.TransitionOn;
        private float transitionPosition = 1f;

        /// <summary>Si es true, deja ver la pantalla de debajo (cuadros de dialogo, pausa).</summary>
        public bool IsPopup { get; protected set; }

        public TimeSpan TransitionOnTime { get; protected set; }
        public TimeSpan TransitionOffTime { get; protected set; }

        /// <summary>0 = totalmente visible, 1 = totalmente fuera.</summary>
        public float TransitionPosition { get { return transitionPosition; } protected set { transitionPosition = value; } }
        public float TransitionAlpha { get { return 1f - TransitionPosition; } }

        public ScreenState ScreenState { get { return screenState; } protected set { screenState = value; } }

        public bool IsExiting { get { return isExiting; } protected internal set { isExiting = value; } }

        public bool IsActive
        {
            get
            {
                return !otherScreenHasFocus &&
                       (screenState == ScreenState.TransitionOn || screenState == ScreenState.Active);
            }
        }

        public ScreenManager ScreenManager { get; internal set; }

        protected GameScreen()
        {
            TransitionOnTime = TimeSpan.Zero;
            TransitionOffTime = TimeSpan.Zero;
        }

        public virtual void LoadContent() { }
        public virtual void UnloadContent() { }

        public virtual void Update(GameTime gameTime, bool otherScreenHasFocus, bool coveredByOtherScreen)
        {
            this.otherScreenHasFocus = otherScreenHasFocus;

            if (isExiting)
            {
                // Si se esta cerrando, hay que hacer la transicion de salida y luego quitarla
                screenState = ScreenState.TransitionOff;
                if (!UpdateTransition(gameTime, TransitionOffTime, 1))
                    ScreenManager.RemoveScreen(this);
            }
            else if (coveredByOtherScreen)
            {
                // Tapada por otra pantalla: sale y queda oculta
                screenState = UpdateTransition(gameTime, TransitionOffTime, 1)
                    ? ScreenState.TransitionOff : ScreenState.Hidden;
            }
            else
            {
                screenState = UpdateTransition(gameTime, TransitionOnTime, -1)
                    ? ScreenState.TransitionOn : ScreenState.Active;
            }
        }

        /// <summary>Devuelve true mientras la transicion no ha terminado.</summary>
        private bool UpdateTransition(GameTime gameTime, TimeSpan time, int direction)
        {
            float delta = (time == TimeSpan.Zero)
                ? 1f
                : (float)(gameTime.ElapsedGameTime.TotalMilliseconds / time.TotalMilliseconds);

            transitionPosition += delta * direction;

            if ((direction < 0 && transitionPosition <= 0) || (direction > 0 && transitionPosition >= 1))
            {
                transitionPosition = MathHelper.Clamp(transitionPosition, 0f, 1f);
                return false;
            }
            return true;
        }

        public virtual void HandleInput(InputState input) { }
        public virtual void Draw(GameTime gameTime) { }

        public void ExitScreen()
        {
            if (TransitionOffTime == TimeSpan.Zero)
                ScreenManager.RemoveScreen(this);
            else
                isExiting = true;
        }
    }
}
