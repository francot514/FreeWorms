using System.Collections.Generic;

namespace WormsMonoGame
{
    /// <summary>
    /// Port de WeaponManager.ts. El orden coincide con los iconos de weapon_icons.png.
    /// Armas del original: escopeta, granada, granada santa, dinamita, jetpack, minigun, cuerda ninja,
    /// taladro y bazuca. Completadas aqui (inacabadas/comentadas en el original): mina terrestre y soplete.
    /// </summary>
    public class WeaponManager
    {
        private readonly List<BaseWeapon> weapons;
        private int currentIndex;

        public WeaponManager()
        {
            weapons = new List<BaseWeapon>();
            weapons.Add(new Shotgun(99));        // 0
            weapons.Add(new HandGrenade(20));    // 1
            weapons.Add(new HolyGrenade(2));     // 2
            weapons.Add(new Dynamite(5));        // 3
            weapons.Add(new LandMine(5));        // 4
            weapons.Add(new JetPack(5));         // 5
            weapons.Add(new Minigun(4));         // 6
            weapons.Add(new NinjaRope(50));      // 7
            weapons.Add(new Drill(3));           // 8
            weapons.Add(new Blowtorch(3));       // 9
            weapons.Add(new Bazooka(15));        // 10
            currentIndex = 1; // granada, igual que el original
        }

        public List<BaseWeapon> Weapons { get { return weapons; } }
        public int CurrentIndex { get { return currentIndex; } }
        public BaseWeapon GetCurrentWeapon() { return weapons[currentIndex]; }

        public void SetCurrentWeapon(int index)
        {
            if (index < 0 || index >= weapons.Count) return;
            if (!GetCurrentWeapon().IsActive && index != currentIndex)
            {
                currentIndex = index;
                Assets.GetSound("weapon_select").Play(0.5f);
            }
        }

        public void NextWeapon() { SetCurrentWeapon((currentIndex + 1) % weapons.Count); }
    }
}
