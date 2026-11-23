using SpaceInvadersArmory;

namespace Models.SpaceShips
{
    // Vaisseau lourd sans bouclier : ignore le temps de rechargement de ses armes de type Explosive.
    public class BWings : Spaceship
    {
        public BWings(Random? random = null) : base("B-Wings", 30, 0, random)
        {
            AddWeaponFromArmory("Hammer");
        }

        protected override bool IgnoresReloadOf(Weapon weapon)
        {
            return weapon.Type == EWeaponType.Explosive;
        }
    }
}
