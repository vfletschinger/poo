namespace Models.SpaceShips
{
    // Bombardier rapide : a une chance sur deux d'esquiver chaque tir reçu.
    public class Rocinante : Spaceship
    {
        public Rocinante(Random? random = null) : base("Rocinante", 3, 5, random)
        {
            AddWeaponFromArmory("Torpille");
        }

        // L'arme ne connaît pas sa cible : c'est donc la cible qui esquive.
        public override void TakeDamages(double damages)
        {
            if (random.NextDouble() < 0.5)
            {
                Console.WriteLine($"   {Name} esquive le tir !");
                return;
            }

            base.TakeDamages(damages);
        }
    }
}
