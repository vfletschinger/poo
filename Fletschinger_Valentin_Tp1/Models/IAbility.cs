using Models.SpaceShips;

namespace Models
{
    // Aptitude spéciale d'un vaisseau, utilisée au début de chaque tour, avant les tirs.
    public interface IAbility
    {
        // spaceships : l'ordre de jeu du tour (contient le vaisseau du joueur).
        void UseAbility(List<Spaceship> spaceships);
    }
}
