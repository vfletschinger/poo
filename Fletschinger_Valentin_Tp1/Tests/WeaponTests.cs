using SpaceInvadersArmory;

namespace Fletschinger_Valentin_Tp1.Tests
{
    public class WeaponTests
    {
        [Fact]
        public void CopyConstructor_CopiesCharacteristics()
        {
            Weapon model = new Weapon("Laser", 2, 3, EWeaponType.Direct, 2);

            Weapon copy = new Weapon(model);

            Assert.NotSame(model, copy);
            Assert.Equal(model.Name, copy.Name);
            Assert.Equal(model.MinDamage, copy.MinDamage);
            Assert.Equal(model.MaxDamage, copy.MaxDamage);
            Assert.Equal(model.Type, copy.Type);
            Assert.Equal(model.ReloadTime, copy.ReloadTime);
        }

        [Fact]
        public void CopyConstructor_DoesNotDoubleExplosiveReloadTwice()
        {
            Weapon hammer = new Weapon("Hammer", 1, 8, EWeaponType.Explosive, 2);

            Weapon copy = new Weapon(hammer);

            Assert.Equal(4, hammer.ReloadTime);
            Assert.Equal(4, copy.ReloadTime);
        }

        [Fact]
        public void CopyConstructor_CopyHasItsOwnReloadCounter()
        {
            Weapon model = new Weapon("Mitrailleuse", 6, 8, EWeaponType.Direct, 1);
            Weapon copy = new Weapon(model);

            copy.DecrementReload();

            Assert.True(copy.IsReady);
            Assert.False(model.IsReady);
        }

        [Fact]
        public void Shoot_WhenNotReady_ReturnsZero()
        {
            Weapon weapon = new Weapon("Laser", 2, 3, EWeaponType.Direct, 2, new FixedRandom(0.5));

            Assert.Equal(0, weapon.Shoot());
        }

        [Fact]
        public void Shoot_IgnoringReload_ShootsEvenWhenNotReady()
        {
            Weapon weapon = new Weapon("Laser", 2, 3, EWeaponType.Direct, 2, new FixedRandom(0.5));

            Assert.Equal(2.5, weapon.Shoot(ignoreReload: true));
        }

        [Fact]
        public void Shoot_ResetsReloadCounter()
        {
            Weapon weapon = new Weapon("Laser", 2, 3, EWeaponType.Direct, 2, new FixedRandom(0.5));
            weapon.DecrementReload();
            weapon.DecrementReload();

            weapon.Shoot();

            Assert.Equal(weapon.ReloadTime, weapon.TimeBeforeReload);
        }

        [Fact]
        public void Shoot_GuidedWeapon_AlwaysDealsMinDamage()
        {
            Weapon missile = new Weapon("Missile", 4, 100, EWeaponType.Guided, 0, new Random(42));

            for (int i = 0; i < 20; i++)
            {
                Assert.Equal(4, missile.Shoot());
            }
        }

        [Fact]
        public void Shoot_ExplosiveWeapon_DoublesDamage()
        {
            Weapon hammer = new Weapon("Hammer", 1, 8, EWeaponType.Explosive, 0, new FixedRandom(0.5));

            // (1 + 0.5 * 7) * 2
            Assert.Equal(9, hammer.Shoot());
        }

        [Fact]
        public void Shoot_DirectWeapon_CanMiss()
        {
            // NextDouble = 0.05 < 0.1 : le tir rate
            Weapon laser = new Weapon("Laser", 2, 3, EWeaponType.Direct, 0, new FixedRandom(0.05));

            Assert.Equal(0, laser.Shoot());
        }
    }
}
