using System.Collections.Generic;
using Microsoft.Xna.Framework.Input;

namespace WormsMonoGame
{
    /// <summary>Estado de teclado con deteccion de flancos (isKeyDown(code, true) del original).</summary>
    public static class Input
    {
        private static KeyboardState current;
        private static KeyboardState previous;
        private static readonly HashSet<Keys> suppressed = new HashSet<Keys>();

        public static void Update()
        {
            previous = current;
            current = Keyboard.GetState();
            suppressed.RemoveWhere(delegate(Keys k) { return current.IsKeyUp(k); });
        }

        /// <summary>Ignora la tecla hasta que se suelte (p. ej. ENTER usado para elegir en un menu).</summary>
        public static void Suppress(Keys key) { suppressed.Add(key); }

        public static bool IsDown(Keys key) { return current.IsKeyDown(key) && !suppressed.Contains(key); }
        public static bool IsPressed(Keys key) { return current.IsKeyDown(key) && previous.IsKeyUp(key) && !suppressed.Contains(key); }
        public static bool IsReleased(Keys key) { return current.IsKeyUp(key) && previous.IsKeyDown(key); }
    }

    /// <summary>Port de Controls.ts.</summary>
    public static class Controls
    {
        public static Keys WalkLeft = Keys.A;
        public static Keys WalkRight = Keys.D;
        public static Keys Jump = Keys.Space;
        public static Keys BackFlip = Keys.Back;
        public static Keys AimUp = Keys.W;
        public static Keys AimDown = Keys.S;
        public static Keys Fire = Keys.Enter;
        public static Keys NextWeapon = Keys.Tab;
    }
}
