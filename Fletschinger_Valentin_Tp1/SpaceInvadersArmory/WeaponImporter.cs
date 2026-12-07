using Extends;

namespace SpaceInvadersArmory
{
    // Fabrique des armes à partir des mots d'un fichier texte et les range dans l'armurerie.
    public class WeaponImporter
    {
        public const int DefaultMinWordLength = 4;

        // Mots trop fréquents pour faire des armes intéressantes
        public static readonly IReadOnlyList<string> DefaultBlacklist = new List<string>
        {
            "avec", "dans", "mais", "pour", "sans", "sous", "sur", "vers",
            "elle", "elles", "nous", "vous", "leur", "leurs",
            "cette", "cela", "ceci", "celui", "celle", "ceux",
            "donc", "alors", "aussi", "comme", "quand", "puis", "tout", "tous", "toute", "toutes",
            "être", "avoir", "fait", "faire", "sont", "était", "plus", "moins", "très", "bien"
        };

        private readonly HashSet<string> blacklist;
        private readonly Random random;

        public int MinWordLength { get; }

        // Les paramètres de validation sont configurables ; sans précision, on utilise les valeurs par défaut.
        public WeaponImporter(int minWordLength = DefaultMinWordLength, IEnumerable<string>? blacklist = null, Random? random = null)
        {
            MinWordLength = minWordLength;
            // La liste noire est normalisée comme les mots du fichier : "Avec" et "avec" sont identiques.
            this.blacklist = (blacklist ?? DefaultBlacklist).Select(word => word.NormalizeText()).ToHashSet();
            this.random = random ?? Random.Shared;
        }

        // Un mot (déjà normalisé) est valide s'il est assez long et absent de la liste noire.
        public bool IsValid(string word)
        {
            return word.Length >= MinWordLength && !blacklist.Contains(word);
        }

        // Compte le nombre d'occurrences de chaque mot valide du fichier.
        // Lève FileNotFoundException si le fichier n'existe pas : c'est à l'appelant de décider
        // comment prévenir l'utilisateur (voir SpaceInvaders.ImportWeapons).
        public Dictionary<string, int> CountWords(string filePath)
        {
            string text = File.ReadAllText(filePath);
            Dictionary<string, int> frequencies = new Dictionary<string, int>();

            foreach (string word in text.NormalizeText().Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                if (!IsValid(word))
                {
                    continue;
                }

                // TryGetValue laisse count à 0 si le mot n'est pas encore dans le dictionnaire
                frequencies.TryGetValue(word, out int count);
                frequencies[word] = count + 1;
            }

            return frequencies;
        }

        // Formule :
        //  - dégâts minimums = fréquence      : plus le mot revient souvent, plus l'arme est costaude ;
        //  - dégâts maximums = fréquence + longueur : un mot long donne une arme plus irrégulière,
        //    qui peut frapper plus fort ;
        //  - rechargement    = 1 + longueur / 4 (division entière) : un mot long fait une arme lourde,
        //    plus lente à recharger (4 à 7 lettres : 2 tours, 8 à 11 lettres : 3 tours...).
        // Le type est tiré au hasard parmi les valeurs de EWeaponType.
        public Weapon CreateWeapon(string word, int frequency)
        {
            EWeaponType[] types = Enum.GetValues<EWeaponType>();
            EWeaponType type = types[random.Next(types.Length)];

            return new Weapon(word, frequency, frequency + word.Length, type, 1 + word.Length / 4);
        }

        // Importe les armes du fichier dans l'armurerie et renvoie le nombre d'armes ajoutées.
        // Un nom déjà présent dans l'armurerie ne crée pas de doublon (voir Armory.Add).
        public int Import(string filePath)
        {
            int addedCount = 0;
            foreach (KeyValuePair<string, int> entry in CountWords(filePath))
            {
                if (Armory.Instance.Add(CreateWeapon(entry.Key, entry.Value)))
                {
                    addedCount++;
                }
            }

            return addedCount;
        }
    }
}
