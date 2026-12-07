namespace Extends
{
    public static class EnumerableExtensions
    {
        // Renvoie les n éléments ayant la plus grande valeur pour le critère donné.
        // Ex. : weapons.Top(w => w.AverageDamage, 5)
        // OrderByDescending est un tri stable : en cas d'égalité, l'ordre d'origine est conservé.
        public static IEnumerable<T> Top<T>(this IEnumerable<T> source, Func<T, double> critere, int n)
        {
            return source.OrderByDescending(critere).Take(n);
        }
    }
}
