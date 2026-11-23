using SpaceInvadersArmory;

namespace Models.SpaceShips
{
    // Chasseur : ignore le temps de rechargement de ses armes de type Direct.
    public class Dart : Spaceship
    {
        public Dart(Random? random = null) : base("Dart", 10, 3, random)
        {
            AddWeaponFromArmory("Laser");
        }

        protected override bool IgnoresReloadOf(Weapon weapon)
        {
            return weapon.Type == EWeaponType.Direct;
        }
    }
}
