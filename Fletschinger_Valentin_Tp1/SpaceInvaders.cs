using Models;
using Models.SpaceShips;
using SpaceInvadersArmory;

namespace Fletschinger_Valentin_Tp1
{
    internal class SpaceInvaders
    {
        // Points de bouclier regagnés au maximum par chaque vaisseau en début de tour
        private const double ShieldRepairPerRound = 2;

        private readonly List<Player> players = new List<Player>();
        private readonly List<Spaceship> enemies = new List<Spaceship>();
        private readonly Armory armory;
        private readonly Random random;
        private int roundNumber = 0;

        // Le joueur qui combat est le premier de la liste
        private Spaceship PlayerShip => players[0].BattleShip;

        private bool IsGameOver => PlayerShip.IsDestroyed || enemies.All(enemy => enemy.IsDestroyed);

        public SpaceInvaders(Random? random = null)
        {
            this.random = random ?? Random.Shared;
            armory = new Armory();
            Spaceship.Armory = armory;
            Init();
        }

        static void Main(string[] args)
        {
            SpaceInvaders spaceInvaders = new SpaceInvaders();

            Console.WriteLine("=== Joueurs ===");
            foreach (Player player in spaceInvaders.players)
            {
                Console.WriteLine(" - " + player);
            }
            Console.WriteLine();

            spaceInvaders.armory.ViewArmory();
            Console.WriteLine();

            spaceInvaders.PlayerShip.ViewShip();
            Console.WriteLine();

            while (!spaceInvaders.IsGameOver)
            {
                spaceInvaders.PlayRound();
            }

            spaceInvaders.ViewResult();
        }

        private void Init()
        {
            players.Add(new Player("Donald", "Trump", "PrixNobelDeLaPaix"));
            players.Add(new Player("Michael", "Jackson", "HeeHee"));
            players.Add(new Player("Jim", "Carrey", "LeGrinch"));

            // Un ennemi de chaque type
            enemies.Add(new Dart(random));
            enemies.Add(new BWings(random));
            enemies.Add(new Rocinante(random));
            enemies.Add(new F18(random));
            enemies.Add(new Tardis(random));
        }

        private void PlayRound()
        {
            roundNumber++;
            Console.WriteLine($"========== Tour {roundNumber} ==========");

            List<Spaceship> turnOrder = BuildTurnOrder();
            Console.WriteLine("Ordre de jeu : " + string.Join(" > ", turnOrder.Select(ship => ship.Name)));

            // 1. Début de tour : rechargement des armes et réparation des boucliers
            foreach (Spaceship ship in turnOrder)
            {
                ship.ReloadWeapons();
                ship.RepairShield(ShieldRepairPerRound);
            }

            // 2. Aptitudes spéciales, avant le premier tir.
            // On parcourt une copie : le Tardis peut modifier l'ordre de jeu pendant la boucle.
            foreach (Spaceship ship in turnOrder.ToList())
            {
                if (!ship.IsDestroyed && ship is IAbility ability)
                {
                    ability.UseAbility(turnOrder);
                }
            }

            // 3. Chaque vaisseau tire à son tour
            foreach (Spaceship ship in turnOrder)
            {
                if (IsGameOver)
                {
                    break;
                }

                if (ship.IsDestroyed)
                {
                    continue;
                }

                // Les ennemis visent le joueur, le joueur vise un ennemi au hasard
                Spaceship target = ship.BelongsToPlayer ? PickRandomAliveEnemy() : PlayerShip;
                Attack(ship, target);
            }

            ViewRoundSummary();
        }

        // Ennemis non détruits, avec le vaisseau du joueur inséré à une position au hasard
        private List<Spaceship> BuildTurnOrder()
        {
            List<Spaceship> turnOrder = enemies.Where(enemy => !enemy.IsDestroyed).ToList();
            turnOrder.Insert(random.Next(turnOrder.Count + 1), PlayerShip);
            return turnOrder;
        }

        private Spaceship PickRandomAliveEnemy()
        {
            List<Spaceship> aliveEnemies = enemies.Where(enemy => !enemy.IsDestroyed).ToList();
            return aliveEnemies[random.Next(aliveEnemies.Count)];
        }

        // Fait tirer attacker sur target et affiche les dégâts réellement subis
        private static void Attack(Spaceship attacker, Spaceship target)
        {
            if (attacker.Weapons.Count == 0)
            {
                return;
            }

            double healthBefore = target.CurrentShield + target.CurrentStructure;
            Console.WriteLine($"{attacker.Name} tire sur {target.Name}");
            attacker.ShootTarget(target);
            double damagesTaken = healthBefore - (target.CurrentShield + target.CurrentStructure);

            Console.WriteLine(damagesTaken > 0
                ? $"   -> {damagesTaken:0.#} dégâts infligés"
                : "   -> aucun dégât (tir raté, esquivé ou armes en rechargement)");

            if (target.IsDestroyed)
            {
                Console.WriteLine($"   *** {target.Name} est détruit ! ***");
            }
        }

        private void ViewRoundSummary()
        {
            Console.WriteLine("--- Fin du tour ---");
            Console.WriteLine(" Joueur : " + PlayerShip);
            foreach (Spaceship enemy in enemies)
            {
                Console.WriteLine(enemy.IsDestroyed ? $" {enemy.Name} : détruit" : " " + enemy);
            }
            Console.WriteLine();
        }

        private void ViewResult()
        {
            Console.WriteLine(PlayerShip.IsDestroyed
                ? $"DÉFAITE : le vaisseau de {players[0].Alias} a été détruit au tour {roundNumber}."
                : $"VICTOIRE : {players[0].Alias} a détruit tous les ennemis en {roundNumber} tours !");
        }
    }
}
