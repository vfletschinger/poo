using Extends;

namespace SpaceInvadersArmory
{
    // Singleton : il n'existe qu'une seule armurerie dans le jeu.
    // sealed : une classe fille pourrait sinon contourner le constructeur privé.
    public sealed class Armory
    {
        private const int TopCount = 5;

        // Lazy<T> crée l'instance au premier accès à Instance, une seule fois (thread-safe).
        private static readonly Lazy<Armory> lazy = new Lazy<Armory>(() => new Armory());

        public static Armory Instance => lazy.Value;

        private readonly List<Weapon> weapons = new List<Weapon>();

        public IReadOnlyList<Weapon> Weapons => weapons;

        // Privé : plus aucun "new Armory()" possible en dehors de la classe.
        private Armory()
        {
            Init();
        }

        private void Init()
        {
            weapons.Add(new Weapon("Laser", 2, 3, EWeaponType.Direct, 2));
            weapons.Add(new Weapon("Hammer", 1, 8, EWeaponType.Explosive, 2));
            weapons.Add(new Weapon("Torpille", 3, 3, EWeaponType.Guided, 2));
            weapons.Add(new Weapon("Mitrailleuse", 6, 8, EWeaponType.Direct, 1));
            weapons.Add(new Weapon("EMG", 1, 7, EWeaponType.Explosive, 2));
            weapons.Add(new Weapon("Missile", 4, 100, EWeaponType.Guided, 4));
        }

        // Le nom identifie une arme, sans tenir compte de la casse ("laser" = "Laser").
        public Weapon? Find(string name)
        {
            return weapons.FirstOrDefault(weapon => string.Equals(weapon.Name, name, StringComparison.OrdinalIgnoreCase));
        }

        public bool Contains(Weapon weapon)
        {
            return Find(weapon.Name) != null;
        }

        // Ajoute l'arme si aucune arme ne porte déjà ce nom (pas de doublon).
        // Renvoie false si l'arme n'a pas été ajoutée.
        public bool Add(Weapon weapon)
        {
            if (Contains(weapon))
            {
                return false;
            }

            weapons.Add(weapon);
            return true;
        }

        // Réponse à la question 3.2 : supprimer ou modifier une arme de l'armurerie n'a AUCUN effet
        // sur les vaisseaux déjà équipés. Depuis le TP2, un vaisseau ne reçoit pas l'arme de
        // l'armurerie mais une COPIE (constructeur de copie de Weapon) : il ne garde aucune
        // référence vers l'objet de l'armurerie. Retirer cet objet de la liste, ou le remplacer
        // par une autre instance, ne touche donc pas aux copies. L'armurerie ne sert que de
        // catalogue au moment de l'équipement.
        public bool Remove(string name)
        {
            Weapon? weapon = Find(name);
            return weapon != null && weapons.Remove(weapon);
        }

        // Les propriétés de Weapon ne sont pas modifiables (contrat IWeapon) : modifier une arme
        // revient à remplacer l'instance portant le même nom par une nouvelle, à la même place.
        // Renvoie false si aucune arme ne porte ce nom.
        public bool Replace(Weapon newWeapon)
        {
            Weapon? oldWeapon = Find(newWeapon.Name);
            if (oldWeapon == null)
            {
                return false;
            }

            weapons[weapons.IndexOf(oldWeapon)] = newWeapon;
            return true;
        }

        // Les 5 armes avec les plus gros dommages moyens
        public IReadOnlyList<Weapon> GetTopAverageDamage()
        {
            return weapons.Top(weapon => weapon.AverageDamage, TopCount).ToList();
        }

        // Les 5 armes possédant les dommages minimums les plus hauts
        public IReadOnlyList<Weapon> GetTopMinDamage()
        {
            return weapons.Top(weapon => weapon.MinDamage, TopCount).ToList();
        }

        // Utilisée par les tests : l'armurerie étant un singleton, son contenu est partagé
        // entre les tests, chaque test la vide donc avant de commencer.
        public void Clear()
        {
            weapons.Clear();
        }

        public void ViewArmory()
        {
            Console.WriteLine("=== Armurerie ===");
            foreach (Weapon weapon in weapons)
            {
                Console.WriteLine(" - " + weapon);
            }
        }
    }
}
