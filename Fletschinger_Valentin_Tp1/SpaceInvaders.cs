using System.Diagnostics.CodeAnalysis;
using System.Globalization;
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
        private readonly Random random;
        private readonly WeaponImporter weaponImporter;
        private int roundNumber = 0;

        // Joueur qui pilote pendant les parties et dont on gère le vaisseau (null : aucun joueur choisi)
        private Player? currentPlayer;

        // Utilisé uniquement pendant une partie, qui ne se lance que s'il y a un joueur courant
        private Spaceship PlayerShip => currentPlayer!.BattleShip;

        private bool IsGameOver => PlayerShip.IsDestroyed || enemies.All(enemy => enemy.IsDestroyed);

        public SpaceInvaders(Random? random = null)
        {
            this.random = random ?? Random.Shared;
            weaponImporter = new WeaponImporter(random: this.random);
            Init();
        }

        // args : arguments du programme. Si un chemin de fichier est passé, il est importé au démarrage.
        // Dans Visual Studio : Propriétés du projet > Déboguer > Arguments de ligne de commande.
        static void Main(string[] args)
        {
            SpaceInvaders spaceInvaders = new SpaceInvaders();

            if (args.Length > 0)
            {
                spaceInvaders.ImportWeapons(args[0]);
            }

            spaceInvaders.MainMenu();
        }

        private void Init()
        {
            players.Add(new Player("Donald", "Trump", "PrixNobelDeLaPaix"));
            players.Add(new Player("Michael", "Jackson", "HeeHee"));
            players.Add(new Player("Jim", "Carrey", "LeGrinch"));
            currentPlayer = players[0];
        }

        // ===================== Menus =====================

        private void MainMenu()
        {
            RunMenu("Space Invaders", "Quitter",
                ("Joueurs", PlayersMenu),
                ("Vaisseau du joueur courant", ShipMenu),
                ("Armurerie", ArmoryMenu),
                ("Lancer une partie", LaunchGame));
        }

        private void PlayersMenu()
        {
            RunMenu("Gestion des joueurs", "Retour",
                ("Afficher les joueurs", ViewPlayers),
                ("Créer un joueur", CreatePlayer),
                ("Supprimer un joueur", DeletePlayer),
                ("Choisir le joueur courant", ChooseCurrentPlayer));
        }

        private void ShipMenu()
        {
            RunMenu("Gestion du vaisseau", "Retour",
                ("Afficher le vaisseau", ViewCurrentShip),
                ("Ajouter une arme", AddWeaponToShip),
                ("Supprimer une arme", RemoveWeaponFromShip));
        }

        private void ArmoryMenu()
        {
            RunMenu("Armurerie", "Retour",
                ("Afficher l'armurerie", () => Armory.Instance.ViewArmory()),
                ("Afficher les meilleures armes", ViewBestWeapons),
                ("Créer des armes depuis un fichier", () => ImportWeapons(ReadText("Chemin du fichier texte"))),
                ("Ajouter une arme", AddWeaponToArmory),
                ("Modifier une arme", EditArmoryWeapon),
                ("Supprimer une arme", RemoveArmoryWeapon));
        }

        // Affiche le menu et exécute l'action choisie (une lambda par entrée) jusqu'à ce que
        // l'utilisateur choisisse 0
        private static void RunMenu(string title, string exitLabel, params (string Label, Action Action)[] entries)
        {
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine($"===== {title} =====");
                for (int i = 0; i < entries.Length; i++)
                {
                    Console.WriteLine($" {i + 1}. {entries[i].Label}");
                }
                Console.WriteLine($" 0. {exitLabel}");

                int choice = ReadInt("Votre choix", 0, entries.Length);
                if (choice == 0)
                {
                    return;
                }

                Console.WriteLine();
                entries[choice - 1].Action();
            }
        }

        // ===================== Joueurs =====================

        private void ViewPlayers()
        {
            Console.WriteLine("=== Joueurs (* = joueur courant) ===");
            foreach (Player player in players)
            {
                string marker = player.Equals(currentPlayer) ? "*" : " ";
                Console.WriteLine($" {marker} {player} - {player.BattleShip}");
            }
        }

        private void CreatePlayer()
        {
            string firstName = ReadText("Prénom");
            string lastName = ReadText("Nom");
            string alias = ReadText("Alias");

            // Deux joueurs sont égaux s'ils ont le même alias (voir Player.Equals)
            if (players.Any(player => player.Alias == alias))
            {
                Console.WriteLine($"L'alias {alias} est déjà pris.");
                return;
            }

            try
            {
                Player player = new Player(firstName, lastName, alias);
                players.Add(player);
                Console.WriteLine($"Joueur {player} créé.");
            }
            catch (ArmoryException e)
            {
                // Le ViperMKII s'équipe depuis l'armurerie : une de ses armes a pu en être supprimée
                Console.WriteLine($"Impossible de créer le vaisseau du joueur : {e.Message}");
            }
        }

        // Question 2.8 : que se passe-t-il si l'on supprime le joueur courant ?
        // Choix : la suppression est autorisée et il n'y a plus de joueur courant (null).
        // L'utilisateur doit alors en choisir un autre avant de gérer un vaisseau ou de lancer une
        // partie (un message le lui rappelle). On ne choisit pas un autre joueur automatiquement :
        // l'utilisateur modifierait sinon, sans s'en rendre compte, le vaisseau d'un joueur
        // qu'il n'a pas sélectionné.
        private void DeletePlayer()
        {
            if (!TryChoose("Joueur à supprimer :", players, out var player))
            {
                return;
            }

            players.Remove(player);
            Console.WriteLine($"Joueur {player} supprimé.");

            if (player.Equals(currentPlayer))
            {
                currentPlayer = null;
                Console.WriteLine("C'était le joueur courant : choisissez un nouveau joueur courant.");
            }
        }

        private void ChooseCurrentPlayer()
        {
            if (TryChoose("Nouveau joueur courant :", players, out var player))
            {
                currentPlayer = player;
                Console.WriteLine($"Joueur courant : {player}");
            }
        }

        // Renvoie false (avec un message) s'il n'y a pas de joueur courant
        private bool TryGetCurrentPlayer([NotNullWhen(true)] out Player? player)
        {
            player = currentPlayer;
            if (player == null)
            {
                Console.WriteLine("Aucun joueur courant : choisissez-en un dans le menu des joueurs.");
                return false;
            }

            return true;
        }

        // ===================== Vaisseau du joueur courant =====================

        private void ViewCurrentShip()
        {
            if (TryGetCurrentPlayer(out Player? player))
            {
                player.BattleShip.ViewShip();
            }
        }

        private void AddWeaponToShip()
        {
            if (!TryGetCurrentPlayer(out Player? player))
            {
                return;
            }

            Spaceship ship = player.BattleShip;
            if (ship.Weapons.Count >= ship.MaxWeapons)
            {
                Console.WriteLine($"Le vaisseau {ship.Name} porte déjà {ship.MaxWeapons} armes : supprimez-en une d'abord.");
                return;
            }

            if (TryChoose("Arme de l'armurerie à ajouter :", Armory.Instance.Weapons, out var model))
            {
                ship.AddWeaponFromArmory(model.Name);
                Console.WriteLine($"{model.Name} ajoutée au vaisseau {ship.Name}.");
            }
        }

        private void RemoveWeaponFromShip()
        {
            if (!TryGetCurrentPlayer(out Player? player))
            {
                return;
            }

            Spaceship ship = player.BattleShip;
            if (TryChoose("Arme à retirer du vaisseau :", ship.Weapons, out var weapon))
            {
                ship.RemoveWeapon(weapon);
                Console.WriteLine($"{weapon.Name} retirée du vaisseau {ship.Name}.");
            }
        }

        // ===================== Partie (boucle de jeu du TP2) =====================

        private void LaunchGame()
        {
            if (!TryGetCurrentPlayer(out Player? player))
            {
                return;
            }

            // Sans arme, le joueur ne pourrait jamais détruire le Tardis (qui ne tire pas) : partie sans fin
            if (player.BattleShip.Weapons.Count == 0)
            {
                Console.WriteLine("Votre vaisseau n'a aucune arme : équipez-le avant de lancer une partie.");
                return;
            }

            // Nouvelle partie : nouveaux ennemis (un de chaque type) et vaisseau du joueur remis à neuf
            enemies.Clear();
            try
            {
                enemies.Add(new Dart(random));
                enemies.Add(new BWings(random));
                enemies.Add(new Rocinante(random));
                enemies.Add(new F18(random));
                enemies.Add(new Tardis(random));
            }
            catch (ArmoryException e)
            {
                // Une arme des ennemis a pu être supprimée de l'armurerie
                Console.WriteLine($"Impossible de créer les ennemis : {e.Message}");
                return;
            }

            roundNumber = 0;
            PlayerShip.Restore();
            PlayerShip.ViewShip();
            Console.WriteLine();

            while (!IsGameOver)
            {
                PlayRound();
            }

            ViewResult();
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
                ? $"DÉFAITE : le vaisseau de {currentPlayer!.Alias} a été détruit au tour {roundNumber}."
                : $"VICTOIRE : {currentPlayer!.Alias} a détruit tous les ennemis en {roundNumber} tours !");
        }

        // ===================== Armurerie =====================

        private static void ViewBestWeapons()
        {
            Console.WriteLine("=== 5 armes avec les plus gros dommages moyens ===");
            foreach (Weapon weapon in Armory.Instance.GetTopAverageDamage())
            {
                Console.WriteLine($" - {weapon} (moyenne {weapon.AverageDamage:0.#})");
            }

            Console.WriteLine("=== 5 armes avec les dommages minimums les plus hauts ===");
            foreach (Weapon weapon in Armory.Instance.GetTopMinDamage())
            {
                Console.WriteLine($" - {weapon}");
            }
        }

        // Importe les armes d'un fichier dans l'armurerie.
        // Un fichier inexistant affiche un message clair au lieu de faire planter le programme.
        private void ImportWeapons(string filePath)
        {
            try
            {
                int addedCount = weaponImporter.Import(filePath);
                Console.WriteLine($"{addedCount} arme(s) ajoutée(s) à l'armurerie depuis \"{filePath}\".");
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine($"Le fichier \"{filePath}\" n'existe pas : aucune arme importée.");
            }
            catch (DirectoryNotFoundException)
            {
                // Levée à la place de FileNotFoundException quand c'est le dossier du chemin qui n'existe pas
                Console.WriteLine($"Le dossier du fichier \"{filePath}\" n'existe pas : aucune arme importée.");
            }
        }

        private static void AddWeaponToArmory()
        {
            string name = ReadText("Nom de la nouvelle arme");
            if (Armory.Instance.Find(name) != null)
            {
                Console.WriteLine($"L'arme {name} existe déjà dans l'armurerie.");
                return;
            }

            Armory.Instance.Add(ReadWeapon(name));
            Console.WriteLine($"{name} ajoutée à l'armurerie.");
        }

        private static void EditArmoryWeapon()
        {
            if (TryChoose("Arme à modifier :", Armory.Instance.Weapons, out var weapon))
            {
                // Weapon n'est pas modifiable (contrat IWeapon) : on la remplace par une nouvelle instance de même nom
                Armory.Instance.Replace(ReadWeapon(weapon.Name));
                Console.WriteLine($"{weapon.Name} modifiée.");
            }
        }

        private static void RemoveArmoryWeapon()
        {
            if (TryChoose("Arme à supprimer :", Armory.Instance.Weapons, out var weapon))
            {
                Armory.Instance.Remove(weapon.Name);
                Console.WriteLine($"{weapon.Name} supprimée de l'armurerie.");
            }
        }

        // Saisie des caractéristiques d'une arme (ajout ou modification)
        private static Weapon ReadWeapon(string name)
        {
            double minDamage = ReadDouble("Dégâts minimums", 0);
            double maxDamage = ReadDouble("Dégâts maximums", minDamage);

            EWeaponType[] types = Enum.GetValues<EWeaponType>();
            for (int i = 0; i < types.Length; i++)
            {
                Console.WriteLine($" {i + 1}. {types[i]}");
            }
            EWeaponType type = types[ReadInt("Type de l'arme", 1, types.Length) - 1];

            int reloadTime = ReadInt("Rechargement en tours (doublé pour une arme explosive)", 0, 10);

            return new Weapon(name, minDamage, maxDamage, type, reloadTime);
        }

        // ===================== Saisies =====================
        // Une saisie invalide (une lettre au lieu d'un nombre, un choix hors menu...) ne fait
        // jamais planter le programme : on affiche un message et on redemande.

        // Texte non vide
        private static string ReadText(string prompt)
        {
            while (true)
            {
                Console.Write($"{prompt} : ");
                string input = (Console.ReadLine() ?? string.Empty).Trim();
                if (input.Length > 0)
                {
                    return input;
                }

                Console.WriteLine("La saisie ne peut pas être vide.");
            }
        }

        // Entier compris entre min et max (inclus)
        private static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write($"{prompt} ({min}-{max}) : ");
                if (int.TryParse(Console.ReadLine(), out int value) && value >= min && value <= max)
                {
                    return value;
                }

                Console.WriteLine($"Saisie invalide : entrez un nombre entier entre {min} et {max}.");
            }
        }

        // Nombre décimal supérieur ou égal à min (la virgule et le point sont acceptés)
        private static double ReadDouble(string prompt, double min)
        {
            while (true)
            {
                Console.Write($"{prompt} (minimum {min}) : ");
                string input = (Console.ReadLine() ?? string.Empty).Replace(',', '.');
                if (double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out double value) && value >= min)
                {
                    return value;
                }

                Console.WriteLine($"Saisie invalide : entrez un nombre supérieur ou égal à {min}.");
            }
        }

        // Fait choisir un élément d'une liste (0 pour annuler).
        // Renvoie false si la liste est vide ou si l'utilisateur annule.
        private static bool TryChoose<T>(string title, IReadOnlyList<T> items, [MaybeNullWhen(false)] out T chosen)
        {
            chosen = default;
            if (items.Count == 0)
            {
                Console.WriteLine("Liste vide.");
                return false;
            }

            Console.WriteLine(title);
            for (int i = 0; i < items.Count; i++)
            {
                Console.WriteLine($" {i + 1}. {items[i]}");
            }
            Console.WriteLine(" 0. Annuler");

            int choice = ReadInt("Votre choix", 0, items.Count);
            if (choice == 0)
            {
                return false;
            }

            chosen = items[choice - 1];
            return true;
        }
    }
}
