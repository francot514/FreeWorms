using System;

namespace FreeWorms
{
#if WINDOWS || LINUX
    /// <summary>
    /// The main class.
    /// </summary>
    public static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            using (var game = new WormsMonoGame.WormsGame())
                game.Run();
        }
    }
#endif
}
