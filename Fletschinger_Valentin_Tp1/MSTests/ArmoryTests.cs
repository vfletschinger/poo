using SpaceInvadersArmory;

namespace Fletschinger_Valentin_Tp1.MSTests
{
    [TestClass]
    public class ArmoryTests
    {
        // L'armurerie est un singleton partagé par tous les tests : on la vide avant chaque test
        [TestInitialize]
        public void Initialize()
        {
            Armory.Instance.Clear();
        }

        // 7 armes ajoutées dans le désordre ; l'ordre par dégâts moyens et l'ordre par dégâts
        // minimums sont différents, pour vérifier que chaque fonction utilise le bon critère.
        private static void AddSevenWeapons()
        {
            //                                          min  max   moyenne
            Armory.Instance.Add(new Weapon("C", 3, 13, EWeaponType.Direct, 1));   // 3   13    8
            Armory.Instance.Add(new Weapon("G", 0, 2, EWeaponType.Direct, 1));    // 0   2     1
            Armory.Instance.Add(new Weapon("A", 1, 39, EWeaponType.Guided, 1));   // 1   39    20
            Armory.Instance.Add(new Weapon("E", 5, 5, EWeaponType.Direct, 1));    // 5   5     5
            Armory.Instance.Add(new Weapon("B", 4, 24, EWeaponType.Explosive, 1)); // 4  24    14
            Armory.Instance.Add(new Weapon("F", 6, 6, EWeaponType.Direct, 1));    // 6   6     6
            Armory.Instance.Add(new Weapon("D", 2, 2, EWeaponType.Guided, 1));    // 2   2     2
        }

        [TestMethod]
        public void Instance_AlwaysReturnsTheSameArmory()
        {
            Assert.IsTrue(ReferenceEquals(Armory.Instance, Armory.Instance));
        }

        [TestMethod]
        public void GetTopAverageDamage_ReturnsFiveBestWeaponsInDescendingOrder()
        {
            AddSevenWeapons();

            IReadOnlyList<Weapon> top = Armory.Instance.GetTopAverageDamage();

            Assert.AreEqual(5, top.Count);
            CollectionAssert.AreEqual(new[] { "A", "B", "C", "F", "E" }, top.Select(weapon => weapon.Name).ToArray());
        }

        [TestMethod]
        public void GetTopMinDamage_ReturnsFiveBestWeaponsInDescendingOrder()
        {
            AddSevenWeapons();

            IReadOnlyList<Weapon> top = Armory.Instance.GetTopMinDamage();

            Assert.AreEqual(5, top.Count);
            CollectionAssert.AreEqual(new[] { "F", "E", "B", "C", "D" }, top.Select(weapon => weapon.Name).ToArray());
        }

        [TestMethod]
        public void GetTopAverageDamage_LessThanFiveWeapons_ReturnsAllWeapons()
        {
            Armory.Instance.Add(new Weapon("Laser", 2, 3, EWeaponType.Direct, 2));
            Armory.Instance.Add(new Weapon("Missile", 4, 100, EWeaponType.Guided, 4));

            IReadOnlyList<Weapon> top = Armory.Instance.GetTopAverageDamage();

            CollectionAssert.AreEqual(new[] { "Missile", "Laser" }, top.Select(weapon => weapon.Name).ToArray());
        }

        [TestMethod]
        public void Add_ExistingName_DoesNotCreateDuplicate()
        {
            Assert.IsTrue(Armory.Instance.Add(new Weapon("Laser", 2, 3, EWeaponType.Direct, 2)));

            Assert.IsFalse(Armory.Instance.Add(new Weapon("laser", 9, 9, EWeaponType.Guided, 1)));
            Assert.AreEqual(1, Armory.Instance.Weapons.Count);
            Assert.AreEqual(2, Armory.Instance.Weapons[0].MinDamage);
        }

        [TestMethod]
        public void Replace_ExistingWeapon_ReplacesInstanceAtSamePosition()
        {
            Armory.Instance.Add(new Weapon("Laser", 2, 3, EWeaponType.Direct, 2));
            Armory.Instance.Add(new Weapon("Missile", 4, 100, EWeaponType.Guided, 4));
            Weapon newLaser = new Weapon("Laser", 5, 6, EWeaponType.Direct, 1);

            Assert.IsTrue(Armory.Instance.Replace(newLaser));

            Assert.AreSame(newLaser, Armory.Instance.Weapons[0]);
            Assert.AreEqual(2, Armory.Instance.Weapons.Count);
        }

        [TestMethod]
        public void Replace_UnknownWeapon_ReturnsFalse()
        {
            Assert.IsFalse(Armory.Instance.Replace(new Weapon("Inconnue", 1, 2, EWeaponType.Direct, 1)));
        }

        [TestMethod]
        public void Remove_ExistingWeapon_RemovesIt()
        {
            Armory.Instance.Add(new Weapon("Laser", 2, 3, EWeaponType.Direct, 2));

            Assert.IsTrue(Armory.Instance.Remove("laser"));

            Assert.AreEqual(0, Armory.Instance.Weapons.Count);
        }

        [TestMethod]
        public void Remove_UnknownWeapon_ReturnsFalse()
        {
            Assert.IsFalse(Armory.Instance.Remove("Inconnue"));
        }
    }
}
