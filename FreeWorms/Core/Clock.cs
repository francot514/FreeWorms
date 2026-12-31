using System;
using Microsoft.Xna.Framework;

namespace WormsMonoGame
{
    /// <summary>Reloj global del juego (reemplaza a Date.now() del original).</summary>
    public static class Clock
    {
        public static double DeltaMs;
        public static double TotalMs;

        public static void Update(GameTime gameTime)
        {
            DeltaMs = gameTime.ElapsedGameTime.TotalMilliseconds;
            TotalMs = gameTime.TotalGameTime.TotalMilliseconds;
        }
    }

    /// <summary>Port de Timer.ts. Trabaja en milisegundos.</summary>
    public class GameTimer
    {
        public double TimePeriod;
        public double Delta;
        public bool IsPaused;

        public GameTimer(double timePeriodMs)
        {
            TimePeriod = timePeriodMs;
            Reset();
        }

        public void Pause() { IsPaused = true; }

        public bool HasTimePeriodPassed()
        {
            return HasTimePeriodPassed(true);
        }

        public bool HasTimePeriodPassed(bool reset)
        {
            if (Delta > TimePeriod)
            {
                if (reset) Delta = 0;
                return true;
            }
            return false;
        }

        public void Reset()
        {
            Delta = 0;
            IsPaused = false;
        }

        public double GetTimeLeft() { return TimePeriod - Delta; }

        public void Update()
        {
            if (!IsPaused) Delta += Clock.DeltaMs;
        }
    }
}
