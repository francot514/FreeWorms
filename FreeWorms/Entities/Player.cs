using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace WormsMonoGame
{
    /// <summary>Port de Player.ts (modo local: los dos jugadores comparten teclado por turnos).</summary>
    public class Player
    {
        public readonly Team Team;
        public readonly int Id;
        private readonly GameSession game;

        public Player(GameSession game, int id)
        {
            this.game = game;
            Id = id;
            Team = new Team(game);
        }

        public void WeaponFireOrCharge()
        {
            Worm worm = Team.GetCurrentWorm();
            BaseWeapon weapon = worm.GetWeapon();

            if (weapon.ForceIndicator.IsRequired() && !weapon.IsActive)
            {
                if (weapon.Ammo > 0 && weapon.ForceIndicator.Charge(3))
                {
                    worm.Fire();
                }
                else if (weapon.Ammo <= 0)
                {
                    game.Hud.Notify("SIN MUNICION: " + weapon.Name, 2500);
                    Assets.GetSound("empty").Play();
                }
            }
            else if (weapon.Ammo <= 0 && !weapon.IsActive)
            {
                // Sin municion: aviso una sola vez por pulsacion
                if (Input.IsPressed(Controls.Fire))
                {
                    game.Hud.Notify("SIN MUNICION: " + weapon.Name, 2500);
                    Assets.GetSound("empty").Play();
                }
            }
            else
            {
                worm.Fire();
            }
        }

        // Teclas de seleccion directa de arma: 1..9, 0 y '-' (11 armas)
        private static readonly Keys[] WeaponKeys =
        {
            Keys.D1, Keys.D2, Keys.D3, Keys.D4, Keys.D5, Keys.D6, Keys.D7, Keys.D8, Keys.D9, Keys.D0, Keys.OemMinus
        };

        public void Update()
        {
            Worm worm = Team.GetCurrentWorm();
            bool myTurn = game.State.GetCurrentPlayer() == this && !game.State.HasNextTurnBeenTriggered() && !game.GameOver;

            if (myTurn)
            {
                BaseWeapon current = worm.GetWeapon();

                // Jetpack, cuerda, taladro, soplete y minigun toman el control del gusano mientras estan activos
                // (ellos mismos leen las teclas que necesitan)
                bool controlBlocked = current.IsActive && current.BlocksWormControl;
                if (!controlBlocked)
                {
                    if (Input.IsPressed(Controls.Jump)) worm.Jump();
                    if (Input.IsPressed(Controls.BackFlip)) worm.BackFlip();
                    if (Input.IsDown(Controls.WalkLeft)) worm.WalkLeft();
                    if (Input.IsDown(Controls.WalkRight)) worm.WalkRight();
                    if (Input.IsDown(Controls.AimUp)) worm.Target.Aim(-0.8f);
                    if (Input.IsDown(Controls.AimDown)) worm.Target.Aim(0.8f);
                    if (Input.IsPressed(Controls.NextWeapon)) Team.WeaponManager.NextWeapon();
                    for (int i = 0; i < WeaponKeys.Length; i++)
                        if (Input.IsPressed(WeaponKeys[i])) Team.WeaponManager.SetCurrentWeapon(i);
                }

                if (Input.IsDown(Controls.Fire))
                {
                    // Armas "de interruptor" (jetpack, cuerda...) solo reaccionan al pulsar, no al mantener
                    if (!current.TriggerOnPress || Input.IsPressed(Controls.Fire))
                        WeaponFireOrCharge();
                }
                else if (Input.IsReleased(Controls.Fire))
                {
                    // Al soltar, se dispara con la fuerza acumulada (keyup del original)
                    BaseWeapon w = worm.GetWeapon();
                    if (w.ForceIndicator.IsRequired() && w.ForceIndicator.GetForce() > 1 && !w.IsActive)
                        worm.Fire();
                }
            }

            UpdateCamera(worm);
            Team.Update();
        }

        private void UpdateCamera(Worm currentWorm)
        {
            Camera cam = game.Camera;

            Worm fastest = game.WormManager.FindFastestMovingWorm();
            if (game.State.PhysicsWorldSettled && fastest != null && fastest.Body.LinearVelocity.Length() > 3)
                cam.PanToPosition(fastest.PositionPx);

            if (game.State.HasNextTurnBeenTriggered()) return;

            if (Input.IsDown(Keys.Up)) { cam.CancelPan(); cam.IncrementY(-15); }
            if (Input.IsDown(Keys.Down)) { cam.CancelPan(); cam.IncrementY(15); }
            if (Input.IsDown(Keys.Left)) { cam.CancelPan(); cam.IncrementX(-15); }
            if (Input.IsDown(Keys.Right)) { cam.CancelPan(); cam.IncrementX(15); }

            if (game.State.PhysicsWorldSettled && currentWorm.Body.LinearVelocity.Length() >= 0.1f)
            {
                cam.PanToPosition(currentWorm.PositionPx);
            }
            else if (game.State.PhysicsWorldSettled && game.State.GetCurrentPlayer() == this)
            {
                BaseWeapon w = Team.WeaponManager.GetCurrentWeapon();
                if (w.IsActive)
                {
                    ThrowableWeapon t = w as ThrowableWeapon;
                    ProjectileWeapon p = w as ProjectileWeapon;
                    if (t != null && t.IsActive) cam.PanToPosition(Physics.VectorMetersToPixels(t.Position));
                    else if (p != null) cam.PanToPosition(Physics.VectorMetersToPixels(p.Position));
                }
            }
        }

        public void Draw(SpriteBatch sb) { Team.Draw(sb); }
    }
}
