using SpaceInvadersArmory;

namespace Models.SpaceShips
{
    public abstract class Spaceship : ISpaceship
    {
        // Choix pour le 11.a : l'armurerie est un membre static de Spaceship.
        // Il n'existe qu'une seule armurerie dans le jeu, partagée par tous les vaisseaux :
        // un membre static correspond exactement à cette idée.
        // Seuls les vaisseaux ont besoin de la lire : le get est protected, seul le set est public.
        public static Armory? Armory { protected get; set; }

        private readonly List<Weapon> weapons = new List<Weapon>();

        // Source de hasard du vaisseau (et de ses armes). Random.Shared par défaut ;
        // les tests peuvent fournir un Random à graine fixe.
        protected readonly Random random;

        public string Name { get; }
        public double MaxStructure { get; }
        public double MaxShield { get; }
        public double CurrentStructure { get; private set; }
        public double CurrentShield { get; private set; }

        public bool IsDestroyed => CurrentStructure <= 0;

        // Faux par défaut : seul le vaisseau du joueur (ViperMKII) redéfinit cette propriété.
        public virtual bool BelongsToPlayer => false;

        public int MaxWeapons => 3;

        public IReadOnlyList<Weapon> Weapons => weapons;

        // Somme des dégâts moyens de toutes les armes du vaisseau
        public double AverageDamages
        {
            get
            {
                double total = 0;
                foreach (Weapon weapon in weapons)
                {
                    total += weapon.AverageDamage;
                }
                return total;
            }
        }

        // protected : la classe est abstraite, seules les classes filles peuvent l'appeler (via base(...)).
        protected Spaceship(string Name, double MaxStructure, double MaxShield, Random? random = null)
        {
            this.Name = Name;
            this.MaxStructure = MaxStructure;
            this.MaxShield = MaxShield;
            this.CurrentStructure = MaxStructure;
            this.CurrentShield = MaxShield;
            this.random = random ?? Random.Shared;
        }

        public void AddWeapon(Weapon weapon)
        {
            if (Armory != null && !Armory.Contains(weapon))
            {
                throw new ArmoryException($"L'arme {weapon.Name} ne fait pas partie de l'armurerie !");
            }

            if (weapons.Count >= MaxWeapons)
            {
                throw new InvalidOperationException($"Le vaisseau {Name} ne peut pas porter plus de {MaxWeapons} armes !");
            }

            weapons.Add(weapon);
        }

        // Équipe le vaisseau avec une COPIE de l'arme de l'armurerie : chaque vaisseau
        // a ainsi son propre compteur de rechargement (pas de référence partagée).
        protected void AddWeaponFromArmory(string weaponName)
        {
            Weapon? model = Armory?.Weapons.FirstOrDefault(weapon => weapon.Name == weaponName);
            if (model == null)
            {
                throw new ArmoryException($"L'arme {weaponName} n'existe pas dans l'armurerie !");
            }

            AddWeapon(new Weapon(model, random));
        }

        // Réponse à la question de réflexion :
        // List.Remove cherche l'élément à retirer en appelant Equals sur chaque élément.
        // Weapon ne redéfinit pas Equals, c'est donc celui de Object qui est utilisé :
        // il compare les références (même objet en mémoire), pas le contenu.
        // Si on passe une autre instance de Weapon portant le même nom, Remove ne la trouve
        // pas, ne retire rien et renvoie false. Pour retirer "par nom", il faudrait redéfinir
        // Equals (et GetHashCode) dans Weapon en comparant Name, comme pour Player.
        public void RemoveWeapon(Weapon weapon)
        {
            weapons.Remove(weapon);
        }

        public void ClearWeapons()
        {
            weapons.Clear();
        }

        public void ViewWeapons()
        {
            if (weapons.Count == 0)
            {
                Console.WriteLine("   Aucune arme");
                return;
            }

            foreach (Weapon weapon in weapons)
            {
                Console.WriteLine("   - " + weapon);
            }
        }

        public void ViewShip()
        {
            Console.WriteLine($"=== Vaisseau {Name} ===");
            Console.WriteLine($" Structure : {CurrentStructure}/{MaxStructure}");
            Console.WriteLine($" Bouclier  : {CurrentShield}/{MaxShield}");
            Console.WriteLine(" Armes :");
            ViewWeapons();
            Console.WriteLine($" Dégâts moyens : {AverageDamages}");
        }

        public void ReloadWeapons()
        {
            foreach (Weapon weapon in weapons)
            {
                weapon.DecrementReload();
            }
        }

        public void RepairShield(double repair)
        {
            CurrentShield = Math.Min(CurrentShield + repair, MaxShield);
        }

        // Le bouclier absorbe ce qu'il peut, le reste est retiré à la structure.
        // virtual : le Rocinante redéfinit cette méthode pour esquiver.
        public virtual void TakeDamages(double damages)
        {
            double absorbedByShield = Math.Min(CurrentShield, damages);
            CurrentShield -= absorbedByShield;
            CurrentStructure = Math.Max(CurrentStructure - (damages - absorbedByShield), 0);
        }

        // Comportement par défaut : tire avec toutes les armes prêtes et inflige le total à la cible.
        // virtual : le ViperMKII le redéfinit pour ne tirer qu'avec une seule arme.
        public virtual void ShootTarget(Spaceship target)
        {
            double totalDamages = 0;
            foreach (Weapon weapon in weapons)
            {
                totalDamages += weapon.Shoot(IgnoresReloadOf(weapon));
            }

            if (totalDamages > 0)
            {
                target.TakeDamages(totalDamages);
            }
        }

        // Indique si le vaisseau peut tirer avec cette arme sans attendre son rechargement.
        // Faux par défaut ; redéfini par le Dart (armes Direct) et le B-Wings (armes Explosive).
        protected virtual bool IgnoresReloadOf(Weapon weapon)
        {
            return false;
        }

        // Détruit immédiatement le vaisseau (utilisé par le F-18 quand il explose).
        protected void Destroy()
        {
            CurrentShield = 0;
            CurrentStructure = 0;
        }

        public override string ToString()
        {
            return $"{Name} [structure {CurrentStructure:0.#}/{MaxStructure}, bouclier {CurrentShield:0.#}/{MaxShield}]";
        }
    }
}
