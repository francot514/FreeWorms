namespace WormsMonoGame
{
    /// <summary>
    /// Catalogo de sprites del juego. Todas son hojas verticales (un fotograma encima de otro,
    /// ancho completo) generadas en data/images/. Cada SpriteDef se registra solo para poder
    /// precargarlas todas como Texture2D al iniciar (Assets.PreloadAll).
    /// Parametros: ruta, nombre, fotograma inicial, numero de fotogramas, ms por fotograma (-1 = sin animar),
    /// y opcionalmente una capa "overlay" que se tine con el color del equipo.
    /// </summary>
    public static class Sprites
    {
        // Evita 'beforefieldinit': el registro queda completo en cuanto se toca la clase.
        static Sprites() { }
        public static int Count { get { return SpriteDef.Registry.Count; } }

        private const string P = "data/images/";

        // ---- Gusanos (48x48 por fotograma, miran a la derecha; la banda se tine con el color del equipo)
        public static readonly SpriteDef WormIdle = new SpriteDef(P + "worm_idle.png", "worm_idle", 0, 4, 170, P + "worm_idle_band.png");
        public static readonly SpriteDef WormWalk = new SpriteDef(P + "worm_walk.png", "worm_walk", 0, 6, 75, P + "worm_walk_band.png");
        public static readonly SpriteDef WormAir  = new SpriteDef(P + "worm_air.png",  "worm_air",  0, 2, 140, P + "worm_air_band.png");
        public static readonly SpriteDef WormDie  = new SpriteDef(P + "worm_die.png",  "worm_die",  0, 5, 240, P + "worm_die_band.png");
        public static readonly SpriteDef Gravestone = new SpriteDef(P + "gravestone.png", "gravestone", 0, 1, -1);

        // ---- Interfaz de juego
        public static readonly SpriteDef Crosshair = new SpriteDef(P + "crosshair.png", "crosshair", 0, 1, -1);
        public static readonly SpriteDef Arrow = new SpriteDef(P + "arrow.png", "arrow", 0, 1, -1);
        public static readonly SpriteDef WeaponIcons = new SpriteDef(P + "weapon_icons.png", "weapon_icons", 0, 11, -1);

        // ---- Armas y proyectiles
        public static readonly SpriteDef Rocket = new SpriteDef(P + "rocket.png", "rocket", 0, 2, 80);
        public static readonly SpriteDef Grenade = new SpriteDef(P + "grenade.png", "grenade", 0, 1, -1);
        public static readonly SpriteDef HolyGrenade = new SpriteDef(P + "holy_grenade.png", "holy_grenade", 0, 1, -1);
        public static readonly SpriteDef Dynamite = new SpriteDef(P + "dynamite.png", "dynamite", 0, 2, 130);
        public static readonly SpriteDef HeldBazooka = new SpriteDef(P + "held_bazooka.png", "held_bazooka", 0, 1, -1);
        public static readonly SpriteDef HeldShotgun = new SpriteDef(P + "held_shotgun.png", "held_shotgun", 0, 1, -1);

        // ---- Armas nuevas
        public static readonly SpriteDef Jetpack = new SpriteDef(P + "jetpack.png", "jetpack", 0, 1, -1);
        public static readonly SpriteDef JetpackFlameDown = new SpriteDef(P + "jetpack_flame_down.png", "jetpack_flame_down", 0, 2, 70);
        public static readonly SpriteDef JetpackFlameSide = new SpriteDef(P + "jetpack_flame_side.png", "jetpack_flame_side", 0, 2, 70);
        public static readonly SpriteDef HeldMinigun = new SpriteDef(P + "held_minigun.png", "held_minigun", 0, 1, -1);
        public static readonly SpriteDef NinjaHook = new SpriteDef(P + "ninja_hook.png", "ninja_hook", 0, 1, -1);
        public static readonly SpriteDef DrillBit = new SpriteDef(P + "drill.png", "drill", 0, 2, 60);
        public static readonly SpriteDef HeldBlowtorch = new SpriteDef(P + "held_blowtorch.png", "held_blowtorch", 0, 1, -1);
        public static readonly SpriteDef BlowtorchFlame = new SpriteDef(P + "blowtorch_flame.png", "blowtorch_flame", 0, 2, 70);
        public static readonly SpriteDef Landmine = new SpriteDef(P + "landmine.png", "landmine", 0, 2, -1);

        // ---- Efectos y escenario
        public static readonly SpriteDef Explosion = new SpriteDef(P + "explosion.png", "explosion", 0, 12, -1);
        public static readonly SpriteDef Clouds = new SpriteDef(P + "clouds.png", "clouds", 0, 3, -1);
    }
}
