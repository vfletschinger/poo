using Models.SpaceShips;
using SpaceInvadersArmory;

namespace Fletschinger_Valentin_Tp1.Tests
{
    // Aptitudes spéciales (interface IAbility) : F-18 et Tardis
    public class AbilityTests
    {
        public AbilityTests()
        {
            Spaceship.Armory = new Armory();
        }

        // Exemple du sujet : joueur en position 1, le F-18 explose en position 0 ou 2
        [Theory]
        [InlineData(0)]
        [InlineData(2)]
        public void F18_NextToPlayer_Explodes(int f18Position)
        {
            ViperMKII player = new ViperMKII();
            F18 f18 = new F18();
            List<Spaceship> turnOrder = new List<Spaceship> { new Dart(), player, new BWings() };
            turnOrder[f18Position] = f18;

            f18.UseAbility(turnOrder);

            Assert.True(f18.IsDestroyed);
            Assert.Equal(5, player.CurrentShield); // 15 - 10
        }

        [Fact]
        public void F18_NotNextToPlayer_DoesNothing()
        {
            ViperMKII player = new ViperMKII();
            F18 f18 = new F18();
            List<Spaceship> turnOrder = new List<Spaceship> { f18, new Dart(), player };

            f18.UseAbility(turnOrder);

            Assert.False(f18.IsDestroyed);
            Assert.Equal(15, player.CurrentShield);
        }

        [Fact]
        public void F18_HasNoWeapon()
        {
            Assert.Empty(new F18().Weapons);
        }

        [Fact]
        public void Tardis_MovesOneShipToAnotherPosition()
        {
            Random random = new Random(42);
            Tardis tardis = new Tardis(random);
            List<Spaceship> original = new List<Spaceship> { new Dart(), new ViperMKII(), new BWings(), tardis };

            for (int i = 0; i < 50; i++)
            {
                List<Spaceship> turnOrder = original.ToList();

                tardis.UseAbility(turnOrder);

                // Mêmes vaisseaux, mais l'ordre a changé
                Assert.Equal(original.Count, turnOrder.Count);
                Assert.True(original.All(ship => turnOrder.Contains(ship)));
                Assert.False(original.SequenceEqual(turnOrder));
            }
        }
    }
}
