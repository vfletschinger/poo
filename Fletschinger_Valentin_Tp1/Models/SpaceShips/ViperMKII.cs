using SpaceInvadersArmory;

namespace Models.SpaceShips
{
    // Vaisseau du joueur : ne tire qu'avec une seule arme prête par tour.
    public class ViperMKII : Spaceship
    {
        public override bool BelongsToPlayer => true;

        public ViperMKII(Random? random = null) : base("ViperMKII", 10, 15, random)
        {
            AddWeaponFromArmory("Mitrailleuse");
            AddWeaponFromArmory("EMG");
            AddWeaponFromArmory("Missile");
        }

        // L'arme est tirée au hasard parmi les armes prêtes,
        // pour ne pas toujours utiliser la mitrailleuse (qui recharge en 1 tour).
        public override void ShootTarget(Spaceship target)
        {
            List<Weapon> readyWeapons = Weapons.Where(weapon => weapon.IsReady).ToList();
            if (readyWeapons.Count == 0)
            {
                return;
            }

            Weapon chosenWeapon = readyWeapons[random.Next(readyWeapons.Count)];
            double damages = chosenWeapon.Shoot();
            Console.WriteLine($"   ({Name} utilise {chosenWeapon.Name})");

            if (damages > 0)
            {
                target.TakeDamages(damages);
            }
        }
    }
}
