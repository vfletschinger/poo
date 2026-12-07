using Extends;

namespace Fletschinger_Valentin_Tp1.MSTests
{
    [TestClass]
    public class StringExtensionsTests
    {
        [TestMethod]
        public void NormalizeText_UppercaseAndPunctuation_GivesLowercaseWordsWithoutPunctuation()
        {
            string normalized = "Bonjour, le MONDE ! L'armurerie est-elle prête ?".NormalizeText();

            Assert.AreEqual("bonjour le monde l armurerie est elle prête", normalized);
        }

        [TestMethod]
        public void NormalizeText_DigitsUnderscoresAndSpaces_AreRemoved()
        {
            string normalized = "  R2-D2_robot   de\t1975\n".NormalizeText();

            Assert.AreEqual("r d robot de", normalized);
        }

        [TestMethod]
        public void NormalizeText_OnlyPunctuation_GivesEmptyString()
        {
            Assert.AreEqual(string.Empty, "?!... ; --".NormalizeText());
        }
    }
}
