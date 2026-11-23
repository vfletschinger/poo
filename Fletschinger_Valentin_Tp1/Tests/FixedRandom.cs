namespace Fletschinger_Valentin_Tp1.Tests
{
    // Faux générateur qui renvoie toujours les mêmes valeurs : permet de forcer
    // un résultat précis (tir réussi, esquive, choix d'arme...) dans les tests.
    public class FixedRandom : Random
    {
        private readonly double doubleValue;
        private readonly int intValue;

        public FixedRandom(double doubleValue, int intValue = 0)
        {
            this.doubleValue = doubleValue;
            this.intValue = intValue;
        }

        public override double NextDouble()
        {
            return doubleValue;
        }

        public override int Next(int maxValue)
        {
            return Math.Min(intValue, maxValue - 1);
        }
    }
}
