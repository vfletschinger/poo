namespace Models.SpaceShips
{
    // Téléporteur sans arme : déplace un vaisseau au hasard à une autre position de l'ordre de jeu.
    public class Tardis : Spaceship, IAbility
    {
        public Tardis(Random? random = null) : base("Tardis", 1, 0, random)
        {
        }

        public void UseAbility(List<Spaceship> spaceships)
        {
            if (spaceships.Count < 2)
            {
                return;
            }

            int from = random.Next(spaceships.Count);
            Spaceship movedShip = spaceships[from];
            spaceships.RemoveAt(from);

            // Nouvelle position tirée parmi toutes les positions sauf celle de départ
            int to = random.Next(spaceships.Count);
            if (to >= from)
            {
                to++;
            }
            spaceships.Insert(to, movedShip);

            Console.WriteLine($"   {Name} téléporte {movedShip.Name} de la position {from} à la position {to}.");
        }
    }
}
