using SpaceInvadersArmory;

namespace Fletschinger_Valentin_Tp1.MSTests
{
    [TestClass]
    public class WeaponImporterTests
    {
        private string tempFilePath = string.Empty;

        // L'armurerie est un singleton partagé par tous les tests : on la vide avant chaque test
        [TestInitialize]
        public void Initialize()
        {
            Armory.Instance.Clear();
            tempFilePath = Path.Combine(Path.GetTempPath(), $"weapons_{Guid.NewGuid()}.txt");
        }

        [TestCleanup]
        public void Cleanup()
        {
            File.Delete(tempFilePath);
        }

        // ---------- Validation ----------

        [TestMethod]
        public void IsValid_TooShortWord_ReturnsFalse()
        {
            WeaponImporter importer = new WeaponImporter(minWordLength: 5);

            Assert.IsFalse(importer.IsValid("tour"));
        }

        [TestMethod]
        public void IsValid_BlacklistedWord_ReturnsFalse()
        {
            // La liste noire est normalisée : "Tambour" bloque "tambour"
            WeaponImporter importer = new WeaponImporter(blacklist: new[] { "Tambour" });

            Assert.IsFalse(importer.IsValid("tambour"));
        }

        [TestMethod]
        public void IsValid_DefaultBlacklistedWord_ReturnsFalse()
        {
            Assert.IsFalse(new WeaponImporter().IsValid("pour"));
        }

        [TestMethod]
        public void IsValid_LongEnoughWordNotBlacklisted_ReturnsTrue()
        {
            WeaponImporter importer = new WeaponImporter(minWordLength: 5, blacklist: new[] { "tambour" });

            Assert.IsTrue(importer.IsValid("essorage"));
            Assert.IsTrue(importer.IsValid("laser"));
        }

        // ---------- Lecture du fichier ----------

        [TestMethod]
        [ExpectedException(typeof(FileNotFoundException))]
        public void Import_MissingFile_ThrowsFileNotFoundException()
        {
            new WeaponImporter().Import(tempFilePath); // le fichier n'a jamais été créé
        }

        [TestMethod]
        public void CountWords_CountsFrequencyOfValidNormalizedWords()
        {
            File.WriteAllText(tempFilePath, "Tambour, TAMBOUR ! le tambour tourne. Essorage : pour le linge.");

            Dictionary<string, int> frequencies = new WeaponImporter().CountWords(tempFilePath);

            Assert.AreEqual(4, frequencies.Count); // tambour, tourne, essorage, linge ("le" trop court, "pour" en liste noire)
            Assert.AreEqual(3, frequencies["tambour"]);
            Assert.AreEqual(1, frequencies["essorage"]);
            Assert.IsFalse(frequencies.ContainsKey("pour"));
        }

        // ---------- Création des armes ----------

        [TestMethod]
        public void CreateWeapon_DamagesAndReloadDependOnLengthAndFrequency()
        {
            Weapon weapon = new WeaponImporter().CreateWeapon("tambour", 3);

            Assert.AreEqual("tambour", weapon.Name);
            Assert.AreEqual(3, weapon.MinDamage);       // fréquence
            Assert.AreEqual(10, weapon.MaxDamage);      // fréquence + longueur
            int expectedReload = 1 + "tambour".Length / 4;
            Assert.AreEqual(weapon.Type == EWeaponType.Explosive ? expectedReload * 2 : expectedReload, weapon.ReloadTime);
        }

        [TestMethod]
        public void Import_SameFileTwice_DoesNotCreateDuplicates()
        {
            File.WriteAllText(tempFilePath, "tambour tambour essorage linge");
            WeaponImporter importer = new WeaponImporter();

            int firstImport = importer.Import(tempFilePath);
            int secondImport = importer.Import(tempFilePath);

            Assert.AreEqual(3, firstImport);
            Assert.AreEqual(0, secondImport);
            Assert.AreEqual(3, Armory.Instance.Weapons.Count);
        }
    }
}
