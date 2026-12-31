using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace WormsMonoGame
{
    /// <summary>
    /// Estado de entrada para los menus (teclado + mando 1) con deteccion de pulsaciones nuevas.
    /// La partida sigue usando la clase estatica Input/Controls.
    /// </summary>
    public class InputState
    {
        public KeyboardState CurrentKeyboardState;
        public KeyboardState LastKeyboardState;
        public GamePadState CurrentGamePadState;
        public GamePadState LastGamePadState;

        public void Update()
        {
            LastKeyboardState = CurrentKeyboardState;
            LastGamePadState = CurrentGamePadState;
            CurrentKeyboardState = Keyboard.GetState();
            CurrentGamePadState = GamePad.GetState(PlayerIndex.One);
        }

        public bool IsNewKeyPress(Keys key)
        {
            return CurrentKeyboardState.IsKeyDown(key) && LastKeyboardState.IsKeyUp(key);
        }

        public bool IsNewButtonPress(Buttons button)
        {
            return CurrentGamePadState.IsButtonDown(button) && LastGamePadState.IsButtonUp(button);
        }

        public bool IsMenuSelect()
        {
            return IsNewKeyPress(Keys.Space) || IsNewKeyPress(Keys.Enter) || IsNewButtonPress(Buttons.A) || IsNewButtonPress(Buttons.Start);
        }

        public bool IsMenuCancel()
        {
            return IsNewKeyPress(Keys.Escape) || IsNewButtonPress(Buttons.B) || IsNewButtonPress(Buttons.Back);
        }

        public bool IsMenuUp()
        {
            return IsNewKeyPress(Keys.Up) || IsNewKeyPress(Keys.W) || IsNewButtonPress(Buttons.DPadUp) || IsNewButtonPress(Buttons.LeftThumbstickUp);
        }

        public bool IsMenuDown()
        {
            return IsNewKeyPress(Keys.Down) || IsNewKeyPress(Keys.S) || IsNewButtonPress(Buttons.DPadDown) || IsNewButtonPress(Buttons.LeftThumbstickDown);
        }

        public bool IsMenuLeft()
        {
            return IsNewKeyPress(Keys.Left) || IsNewKeyPress(Keys.A) || IsNewButtonPress(Buttons.DPadLeft) || IsNewButtonPress(Buttons.LeftThumbstickLeft);
        }

        public bool IsMenuRight()
        {
            return IsNewKeyPress(Keys.Right) || IsNewKeyPress(Keys.D) || IsNewButtonPress(Buttons.DPadRight) || IsNewButtonPress(Buttons.LeftThumbstickRight);
        }

        public bool IsPauseGame()
        {
            return IsNewKeyPress(Keys.Escape) || IsNewButtonPress(Buttons.Back) || IsNewButtonPress(Buttons.Start);
        }
    }
}
