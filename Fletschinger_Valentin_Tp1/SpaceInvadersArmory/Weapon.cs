namespace SpaceInvadersArmory
{
    public class Weapon : IWeapon
    {
        // Source de hasard de l'arme. Random.Shared par défaut ; les tests peuvent
        // fournir un Random à graine fixe pour obtenir des tirs reproductibles.
        private readonly Random random;

        public string Name { get; }
        public double MinDamage { get; }
        public double MaxDamage { get; }
        public EWeaponType Type { get; }

        // Temps de rechargement en nombre de tours (doublé pour les armes explosives)
        public int ReloadTime { get; }

        // Nombre de tours restant avant que l'arme puisse tirer
        public int TimeBeforeReload { get; private set; }

        public double AverageDamage => (MinDamage + MaxDamage) / 2;

        public bool IsReady => TimeBeforeReload == 0;

        public Weapon(string Name, double MinDamage, double MaxDamage, EWeaponType Type, int ReloadTime, Random? random = null)
        {
            this.Name = Name;
            this.MinDamage = MinDamage;
            this.MaxDamage = MaxDamage;
            this.Type = Type;
            this.ReloadTime = Type == EWeaponType.Explosive ? ReloadTime * 2 : ReloadTime;
            this.TimeBeforeReload = this.ReloadTime;
            this.random = random ?? Random.Shared;
        }

        // Constructeur de copie : la copie a son propre compteur de rechargement.
        // On ne passe pas par le constructeur principal, sinon le ReloadTime
        // (déjà doublé pour une arme explosive) serait doublé une seconde fois.
        public Weapon(Weapon model, Random? random = null)
        {
            this.Name = model.Name;
            this.MinDamage = model.MinDamage;
            this.MaxDamage = model.MaxDamage;
            this.Type = model.Type;
            this.ReloadTime = model.ReloadTime;
            this.TimeBeforeReload = this.ReloadTime;
            this.random = random ?? model.random;
        }

        public void DecrementReload()
        {
            if (TimeBeforeReload > 0)
            {
                TimeBeforeReload--;
            }
        }

        public double Shoot()
        {
            return Shoot(false);
        }

        // ignoreReload permet à certains vaisseaux (Dart, B-Wings) de tirer
        // même si l'arme n'est pas rechargée.
        public double Shoot(bool ignoreReload)
        {
            if (!ignoreReload && !IsReady)
            {
                return 0;
            }

            double damage = MinDamage + random.NextDouble() * (MaxDamage - MinDamage);

            switch (Type)
            {
                case EWeaponType.Direct:
                    // 1 chance sur 10 de rater
                    if (random.NextDouble() < 0.1)
                    {
                        damage = 0;
                    }
                    break;

                case EWeaponType.Explosive:
                    // Dégâts doublés, mais 1 chance sur 4 de rater
                    damage *= 2;
                    if (random.NextDouble() < 0.25)
                    {
                        damage = 0;
                    }
                    break;

                case EWeaponType.Guided:
                    // Touche toujours, avec les dégâts minimums
                    damage = MinDamage;
                    break;
            }

            TimeBeforeReload = ReloadTime;
            return damage;
        }

        public override string ToString()
        {
            return $"{Name} ({Type}) : {MinDamage}-{MaxDamage} dégâts, rechargement {ReloadTime} tour(s)";
        }
    }
}
