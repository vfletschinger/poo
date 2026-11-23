namespace Models.SpaceShips
{
    // Kamikaze sans arme : explose s'il est juste à côté du joueur dans l'ordre de jeu.
    public class F18 : Spaceship, IAbility
    {
        private const double ExplosionDamages = 10;

        public F18(Random? random = null) : base("F-18", 15, 0, random)
        {
        }

        public void UseAbility(List<Spaceship> spaceships)
        {
            int myPosition = spaceships.IndexOf(this);
            int playerPosition = spaceships.FindIndex(ship => ship.BelongsToPlayer);

            // Au contact = positions voisines dans la liste
            if (myPosition < 0 || playerPosition < 0 || Math.Abs(myPosition - playerPosition) != 1)
            {
                return;
            }

            Spaceship player = spaceships[playerPosition];
            Console.WriteLine($"   {Name} : \"Salut les mecs c'est moi !\" Il explose sur {player.Name} ({ExplosionDamages} dégâts) !");
            player.TakeDamages(ExplosionDamages);
            Destroy();
        }
    }
}
