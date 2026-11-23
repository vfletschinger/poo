using Models.SpaceShips;
using SpaceInvadersArmory;

namespace Fletschinger_Valentin_Tp1.Tests
{
    // Comportements spécifiques de chaque vaisseau
    public class EnemyShipsTests
    {
        public EnemyShipsTests()
        {
            Spaceship.Armory = new Armory();
        }

        [Fact]
        public void Dart_ShootsDirectWeaponEveryRound()
        {
            // Laser : (2 + 0.5 * 1) = 2.5 dégâts, jamais raté avec 0.5
            Dart dart = new Dart(new FixedRandom(0.5));
            BWings target = new BWings(); // 30 de structure, pas de bouclier

            dart.ShootTarget(target);
            dart.ShootTarget(target);

            Assert.Equal(25, target.CurrentStructure);
        }

        [Fact]
        public void BWings_ShootsExplosiveWeaponEveryRound()
        {
            // Hammer : (1 + 0.5 * 7) * 2 = 9 dégâts
            BWings bWings = new BWings(new FixedRandom(0.5));
            BWings target = new BWings();

            bWings.ShootTarget(target);
            bWings.ShootTarget(target);

            Assert.Equal(12, target.CurrentStructure);
        }

        [Fact]
        public void Rocinante_DodgesWhenRandomIsBelowHalf()
        {
            Rocinante rocinante = new Rocinante(new FixedRandom(0.4));

            rocinante.TakeDamages(4);

            Assert.Equal(5, rocinante.CurrentShield);
            Assert.Equal(3, rocinante.CurrentStructure);
        }

        [Fact]
        public void Rocinante_TakesDamagesWhenRandomIsAboveHalf()
        {
            Rocinante rocinante = new Rocinante(new FixedRandom(0.6));

            rocinante.TakeDamages(4);

            Assert.Equal(1, rocinante.CurrentShield);
        }

        [Fact]
        public void Rocinante_DodgesAboutHalfOfTheShots()
        {
            // Graine fixe : le résultat est toujours le même d'une exécution à l'autre
            Random random = new Random(42);
            int hits = 0;

            for (int i = 0; i < 1000; i++)
            {
                Rocinante rocinante = new Rocinante(random);
                rocinante.TakeDamages(1);
                if (rocinante.CurrentShield < rocinante.MaxShield)
                {
                    hits++;
                }
            }

            Assert.InRange(hits, 450, 550);
        }

        [Fact]
        public void ViperMKII_ShootsWithOnlyOneWeaponPerRound()
        {
            ViperMKII viper = new ViperMKII(new FixedRandom(0.5, intValue: 1));
            for (int i = 0; i < 4; i++)
            {
                viper.ReloadWeapons(); // les 3 armes sont prêtes
            }

            viper.ShootTarget(new BWings());

            Assert.Equal(1, viper.Weapons.Count(weapon => !weapon.IsReady));
            Assert.False(viper.Weapons[1].IsReady); // l'arme n°1 (EMG) a été choisie
        }

        [Fact]
        public void ViperMKII_WithoutReadyWeapon_DoesNotShoot()
        {
            ViperMKII viper = new ViperMKII(new FixedRandom(0.5));
            BWings target = new BWings();

            viper.ShootTarget(target);

            Assert.Equal(30, target.CurrentStructure);
        }
    }
}
