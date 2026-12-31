using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace WormsMonoGame
{
    /// <summary>Port de Utilies.ts (solo lo necesario para la version de escritorio).</summary>
    public static class Utilities
    {
        public static readonly System.Random Rng = new System.Random();

        // Inclusivo en ambos extremos, igual que el original.
        public static int Random(int min, int max)
        {
            return Rng.Next(min, max + 1);
        }

        private static readonly Dictionary<string, List<object>> pickUniqueRemaining = new Dictionary<string, List<object>>();

        /// <summary>Elige un elemento sin repetirlo hasta agotar la coleccion (pickUnqine).</summary>
        public static T PickUnique<T>(IList<T> collection, string id)
        {
            List<object> remaining;
            if (!pickUniqueRemaining.TryGetValue(id, out remaining) || remaining.Count == 0)
            {
                remaining = new List<object>();
                for (int i = 0; i < collection.Count; i++) remaining.Add(collection[i]);
                pickUniqueRemaining[id] = remaining;
            }
            int index = Random(0, remaining.Count - 1);
            T item = (T)remaining[index];
            remaining.RemoveAt(index);
            return item;
        }

        public static void ResetPickUnique() { pickUniqueRemaining.Clear(); }

        public static float ToRadians(float degrees) { return degrees * (float)(Math.PI / 180.0); }
        public static float ToDegrees(float radians) { return radians * (float)(180.0 / Math.PI); }

        public static Vector2 AngleToVector(float angle)
        {
            return new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle));
        }

        public static float VectorToAngle(Vector2 v)
        {
            return (float)Math.Atan2(v.Y, v.X);
        }

        public static int Sign(float v)
        {
            if (v > 0) return 1;
            if (v < 0) return -1;
            return 0;
        }

        public static Color ParseHexColor(string hex)
        {
            hex = hex.TrimStart('#');
            return new Color(
                Convert.ToInt32(hex.Substring(0, 2), 16),
                Convert.ToInt32(hex.Substring(2, 2), 16),
                Convert.ToInt32(hex.Substring(4, 2), 16));
        }
    }

    /// <summary>Port de NameGenerator.ts.</summary>
    public static class NameGenerator
    {
        private static readonly string[] Names = new string[]
        {
            "Anders Hejlsberg", "Ted Henter", "Andy Hertzfeld", "Rich Hickey", "Grace Hopper", "Dave Hyatt",
            "Miguel de Icaza", "Toru Iwatani", "Bo Jangeborg", "Paul Jardetzky", "Lynne Jolitz", "William Jolitz",
            "Bill Joy", "Mitch Kapor", "Phil Katz", "Brian Kernighan", "Dennis Ritchie", "Jim Knopf",
            "Andre LaMothe", "Leslie Lamport", "Butler Lampson", "Sam Lantinga", "Rasmus Lerdorf", "Linus Torvalds"
        };

        public static string RandomName() { return Utilities.PickUnique(Names, "names"); }
    }
}
