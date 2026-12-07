using System.Text.RegularExpressions;

namespace Extends
{
    public static class StringExtensions
    {
        // Tout ce qui n'est pas une lettre : ponctuation, chiffres, '_' et espacements.
        // \W = tout sauf [lettre, chiffre, _] ; on y ajoute \d et _ pour ne garder que les lettres.
        // Le + remplace une suite de ces caractères par un seul espace.
        // static readonly : la regex est construite une seule fois, pas à chaque appel.
        private static readonly Regex NonLetters = new Regex(@"[\W\d_]+");

        // Normalisation d'un texte : minuscules, sans ponctuation, mots séparés par un seul espace.
        // Ex. : "Bonjour, le MONDE !" -> "bonjour le monde"
        //
        // Le sujet demande une méthode d'extension "Normalize", mais string possède déjà une
        // méthode d'instance Normalize() (normalisation Unicode). Le compilateur choisit toujours
        // une méthode d'instance applicable avant une méthode d'extension : "texte.Normalize()"
        // appellerait donc celle du framework et la nôtre ne serait jamais utilisée.
        // D'où le nom NormalizeText.
        public static string NormalizeText(this string text)
        {
            return NonLetters.Replace(text.ToLowerInvariant(), " ").Trim();
        }
    }
}
