using System.Collections.Generic;
using SpaceInvadersArmory;
using Models.SpaceShips;

namespace Models
{
    public interface ISpaceship
    {
        string Name { get; }
        double MaxStructure { get; }
        double MaxShield { get; }
        double CurrentStructure { get; }
        double CurrentShield { get; }
        bool IsDestroyed { get; }
        int MaxWeapons { get; }
        IReadOnlyList<Weapon> Weapons { get; }
        double AverageDamages { get; }
        void AddWeapon(Weapon weapon);
        void RemoveWeapon(Weapon weapon);
        void ClearWeapons();
        void ViewShip();
        void ViewWeapons();
        /// Vrai si le vaisseau est celui du joueur.
        bool BelongsToPlayer { get; }

        /// Répartit les dégâts d'un tir réussi : le bouclier absorbe en premier,
        /// puis la structure. Ni le bouclier ni la structure ne descendent sous 0.
        void TakeDamages(double damages);

        ///Ajoute des points de bouclier, sans dépasser MaxShield.
        void RepairShield(double repair);

        /// Tire sur le vaisseau cible avec toutes les armes prêtes.
        /// Les classes filles peuvent redéfinir ce comportement.
        void ShootTarget(Spaceship target);

        ///Appelle DecrementReload() sur chaque arme du vaisseau.
        void ReloadWeapons();
    }
}
