using Extends;

namespace Fletschinger_Valentin_Tp1.MSTests
{
    [TestClass]
    public class EnumerableExtensionsTests
    {
        [TestMethod]
        public void Top_ReturnsTheNBiggestElementsInDescendingOrder()
        {
            int[] numbers = { 4, 9, 1, 7, 3 };

            int[] top = numbers.Top(number => number, 3).ToArray();

            CollectionAssert.AreEqual(new[] { 9, 7, 4 }, top);
        }

        [TestMethod]
        public void Top_UsesTheGivenCriterion()
        {
            string[] words = { "laser", "tambour", "emg", "missile" };

            string[] top = words.Top(word => -word.Length, 2).ToArray(); // les plus courts d'abord

            CollectionAssert.AreEqual(new[] { "emg", "laser" }, top);
        }
    }
}
