using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace WormsMonoGame
{
    /// <summary>
    /// Aplica las opciones de video: modo de pantalla (ventana / completa / sin bordes), resolucion,
    /// vsync, y adapta el tamano de la ventana al escritorio para que nunca se salga de la pantalla.
    /// </summary>
    public static class VideoManager
    {
        private static GraphicsDeviceManager graphics;
        private static GameWindow window;
        private static bool applying;

        // Margenes que se reservan en modo ventana (barra de titulo, bordes y barra de tareas)
        private const int MarginX = 24;
        private const int MarginY = 120;
        private const int MinWidth = 800, MinHeight = 450;

        private static readonly Point[] StandardSizes =
        {
            new Point(800, 600), new Point(1024, 768), new Point(1280, 720), new Point(1366, 768),
            new Point(1600, 900), new Point(1920, 1080), new Point(2560, 1440), new Point(3840, 2160)
        };

        public static void Initialize(GraphicsDeviceManager gdm, GameWindow gameWindow)
        {
            graphics = gdm;
            window = gameWindow;
            window.ClientSizeChanged += OnClientSizeChanged;
        }

        /// <summary>Tamano del escritorio del monitor principal.</summary>
        public static Point DesktopSize
        {
            get
            {
                DisplayMode dm = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode;
                return new Point(dm.Width, dm.Height);
            }
        }

        /// <summary>Area maxima de cliente de una ventana normal en este escritorio.</summary>
        public static Point WindowedMaxSize
        {
            get
            {
                Point d = DesktopSize;
                return new Point(Math.Max(MinWidth, d.X - MarginX), Math.Max(MinHeight, d.Y - MarginY));
            }
        }

        // ---------------------------------------------------------------- resoluciones
        /// <summary>Lista de resoluciones elegibles para un modo. El indice 0 (0,0) es AUTO.</summary>
        public static List<Point> AvailableResolutions(int mode, Point current)
        {
            List<Point> list = new List<Point>();
            list.Add(Point.Zero); // AUTO

            if (mode == Settings.ModeBorderless) return list; // siempre usa el escritorio

            if (mode == Settings.ModeFullscreen)
            {
                foreach (DisplayMode dm in GraphicsAdapter.DefaultAdapter.SupportedDisplayModes)
                {
                    Point p = new Point(dm.Width, dm.Height);
                    if (p.X >= 800 && p.Y >= 600 && !list.Contains(p)) list.Add(p);
                }
                if (list.Count == 1) list.AddRange(StandardSizes);
            }
            else
            {
                Point max = WindowedMaxSize;
                foreach (Point p in StandardSizes)
                    if (p.X <= max.X && p.Y <= max.Y) list.Add(p);
            }

            list.Sort(delegate(Point a, Point b)
            {
                if (a == Point.Zero) return b == Point.Zero ? 0 : -1;
                if (b == Point.Zero) return 1;
                int c = a.X.CompareTo(b.X);
                return c != 0 ? c : a.Y.CompareTo(b.Y);
            });

            // Tamano personalizado (por ejemplo, arrastrando el borde de la ventana)
            if (current != Point.Zero && !list.Contains(current)) list.Add(current);
            return list;
        }

        /// <summary>Tamano real (en pixeles) que se usara para esa combinacion modo/resolucion.</summary>
        public static Point ResolveSize(int mode, int width, int height)
        {
            Point desktop = DesktopSize;

            if (mode == Settings.ModeBorderless) return desktop;

            if (mode == Settings.ModeFullscreen)
            {
                if (width == 0) return desktop;
                return new Point(width, height);
            }

            // Ventana
            Point max = WindowedMaxSize;
            if (width == 0)
            {
                // AUTO: ocupa ~85 % del escritorio manteniendo 16:9
                float tw = desktop.X * 0.85f, th = desktop.Y * 0.85f;
                float w = Math.Min(tw, th * 16f / 9f);
                return Even(Math.Max(MinWidth, Math.Min(max.X, (int)w)), Math.Max(MinHeight, Math.Min(max.Y, (int)(w * 9f / 16f))));
            }

            // Tamano elegido: si no cabe en la pantalla, se reduce conservando la proporcion
            float k = Math.Min(1f, Math.Min(max.X / (float)width, max.Y / (float)height));
            return Even(Math.Max(MinWidth, (int)(width * k)), Math.Max(MinHeight, (int)(height * k)));
        }

        private static Point Even(int w, int h) { return new Point(w & ~1, h & ~1); }

        // ---------------------------------------------------------------- aplicar
        /// <param name="applyNow">false antes de crear el dispositivo (solo prepara los valores).</param>
        public static void Apply(bool applyNow)
        {
            Point size = ResolveSize(Settings.DisplayMode, Settings.ResWidth, Settings.ResHeight);
            applying = true;
            try
            {
                bool windowed = Settings.DisplayMode == Settings.ModeWindowed;
                window.AllowUserResizing = windowed;
                window.IsBorderless = Settings.DisplayMode == Settings.ModeBorderless;
                graphics.IsFullScreen = Settings.DisplayMode == Settings.ModeFullscreen;
                graphics.PreferredBackBufferWidth = size.X;
                graphics.PreferredBackBufferHeight = size.Y;
                graphics.SynchronizeWithVerticalRetrace = Settings.VSync;

                if (applyNow)
                {
                    graphics.ApplyChanges();
                    PositionWindow(size);
                }
            }
            finally
            {
                applying = false;
            }
        }

        /// <summary>Centra la ventana (modo ventana) o la pega a la esquina (sin bordes).</summary>
        public static void PositionWindow(Point size)
        {
            Point desktop = DesktopSize;
            if (Settings.DisplayMode == Settings.ModeWindowed)
                window.Position = new Point(Math.Max(0, (desktop.X - size.X) / 2), Math.Max(0, (desktop.Y - size.Y) / 2 - 20));
            else if (Settings.DisplayMode == Settings.ModeBorderless)
                window.Position = Point.Zero;
        }

        public static void PositionWindow()
        {
            PositionWindow(new Point(graphics.PreferredBackBufferWidth, graphics.PreferredBackBufferHeight));
        }

        // Si el jugador redimensiona la ventana a mano, el backbuffer debe seguirla (si no, la imagen se estira)
        private static void OnClientSizeChanged(object sender, EventArgs e)
        {
            if (applying || graphics == null || Settings.DisplayMode != Settings.ModeWindowed) return;

            int w = window.ClientBounds.Width, h = window.ClientBounds.Height;
            if (w < 200 || h < 200) return; // minimizada
            if (w == graphics.PreferredBackBufferWidth && h == graphics.PreferredBackBufferHeight) return;

            applying = true;
            try
            {
                graphics.PreferredBackBufferWidth = w;
                graphics.PreferredBackBufferHeight = h;
                graphics.ApplyChanges();
                Settings.ResWidth = w;     // queda como tamano personalizado
                Settings.ResHeight = h;
            }
            finally
            {
                applying = false;
            }
        }
    }
}
