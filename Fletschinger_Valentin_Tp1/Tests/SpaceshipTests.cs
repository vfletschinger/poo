using Models.SpaceShips;
using SpaceInvadersArmory;

namespace Fletschinger_Valentin_Tp1.Tests
{
    // Comportement commun à tous les vaisseaux (classe Spaceship), testé à travers des classes filles.
    public class SpaceshipTests
    {
        public SpaceshipTests()
        {
            // Les vaisseaux s'équipent depuis l'armurerie dans leur constructeur
            Spaceship.Armory = new Armory();
        }

        [Fact]
        public void TakeDamages_ShieldAbsorbsFirst()
        {
            Dart dart = new Dart(); // structure 10, bouclier 3

            dart.TakeDamages(2);

            Assert.Equal(1, dart.CurrentShield);
            Assert.Equal(10, dart.CurrentStructure);
        }

        [Fact]
        public void TakeDamages_RemainingDamagesGoToStructure()
        {
            Dart dart = new Dart();

            dart.TakeDamages(5);

            Assert.Equal(0, dart.CurrentShield);
            Assert.Equal(8, dart.CurrentStructure);
        }

        [Fact]
        public void TakeDamages_DamagesEqualToShield_OnlyShieldIsHit()
        {
            Dart dart = new Dart();

            dart.TakeDamages(3);

            Assert.Equal(0, dart.CurrentShield);
            Assert.Equal(10, dart.CurrentStructure);
        }

        [Fact]
        public void TakeDamages_NeverGoesBelowZero()
        {
            Dart dart = new Dart();

            dart.TakeDamages(1000);

            Assert.Equal(0, dart.CurrentShield);
            Assert.Equal(0, dart.CurrentStructure);
            Assert.True(dart.IsDestroyed);
        }

        [Fact]
        public void RepairShield_DoesNotExceedMaxShield()
        {
            Dart dart = new Dart();
            dart.TakeDamages(2); // bouclier 1/3

            dart.RepairShield(1);
            Assert.Equal(2, dart.CurrentShield);

            dart.RepairShield(10);
            Assert.Equal(3, dart.CurrentShield);
        }

        [Fact]
        public void ReloadWeapons_DecrementsEveryWeapon()
        {
            ViperMKII viper = new ViperMKII();
            int[] before = viper.Weapons.Select(weapon => weapon.TimeBeforeReload).ToArray();

            viper.ReloadWeapons();

            for (int i = 0; i < viper.Weapons.Count; i++)
            {
                Assert.Equal(before[i] - 1, viper.Weapons[i].TimeBeforeReload);
            }
        }

        [Fact]
        public void Ships_ReceiveCopiesOfArmoryWeapons()
        {
            Dart first = new Dart();
            Dart second = new Dart();

            Assert.NotSame(first.Weapons[0], second.Weapons[0]);

            first.ReloadWeapons();
            Assert.NotEqual(first.Weapons[0].TimeBeforeReload, second.Weapons[0].TimeBeforeReload);
        }

        [Fact]
        public void ShootTarget_DefaultShip_WaitsForReload()
        {
            Rocinante rocinante = new Rocinante(new FixedRandom(0.5)); // Torpille : 3 dégâts, rechargement 2
            BWings target = new BWings();

            rocinante.ShootTarget(target);
            Assert.Equal(30, target.CurrentStructure);

            rocinante.ReloadWeapons();
            rocinante.ReloadWeapons();
            rocinante.ShootTarget(target);
            Assert.Equal(27, target.CurrentStructure);
        }

        [Fact]
        public void BelongsToPlayer_OnlyTrueForViperMKII()
        {
            Assert.True(new ViperMKII().BelongsToPlayer);
            Assert.False(new Dart().BelongsToPlayer);
            Assert.False(new BWings().BelongsToPlayer);
            Assert.False(new Rocinante().BelongsToPlayer);
            Assert.False(new F18().BelongsToPlayer);
            Assert.False(new Tardis().BelongsToPlayer);
        }

        [Fact]
        public void AddWeapon_WeaponNotInArmory_Throws()
        {
            Dart dart = new Dart();

            Assert.Throws<ArmoryException>(() => dart.AddWeapon(new Weapon("Canon à confettis", 1, 2, EWeaponType.Direct, 1)));
        }
    }
}
