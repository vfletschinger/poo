# Charte d'utilisation de l'IA

## Outil utilisé

**Claude Code** (assistant de programmation d'Anthropic), pour les trois TP.

---

## TP1

### Ce que j'ai codé moi-même

J'ai écrit seul les parties 0 à 5 : création du projet et des dossiers, classe `Player`, classe `SpaceInvaders`, classes `Spaceship`, `Weapon` et `EWeaponType`, et le début de la classe `Armory`.

### Ce qui a été généré avec l'IA

Le code a été généré par l'IA **à partir du point 5.3** (`ViewArmory`) et pour tout le **reste du sujet** :

- partie 6 : armes du vaisseau (`AddWeapon`, `RemoveWeapon`, `ClearWeapons`, `ViewWeapons`, `AverageDamages`, `ViewShip`) ;
- partie 7 : vaisseau par défaut du joueur (`BattleShip`) ;
- partie 8 : utilisation de l'armurerie et des vaisseaux dans `SpaceInvaders` ;
- partie 9 : rechargement et tir des armes (`ReloadTime`, `TimeBeforeReload`, `DecrementReload`, `IsReady`, `Shoot`) ;
- partie 10 : mise en conformité avec les interfaces `IPlayer`, `ISpaceship` et `IWeapon` ;
- partie 11.a : classe `ArmoryException`.

Pour faire tout ça, l'IA a aussi retouché du code que j'avais écrit dans les parties 1 à 5 :

- mes champs privés sont devenus des propriétés en lecture seule (`{ get; }` ou `{ get; private set; }`), comme le demandent le sujet et les interfaces ;
- l'alias du joueur n'est plus formaté ;
- les namespaces ont été adaptés (`Models`, `Models.SpaceShips`, `SpaceInvadersArmory`) pour correspondre aux interfaces fournies.

### Pourquoi

Le sujet est long, et une bonne partie des questions qui suivent la partie 5 sont répétitives : propriétés, ajout et suppression dans une liste, affichage. Pour gagner du temps, j'ai préféré faire générer cette partie par l'IA, puis passer mon temps à relire et à comprendre le code produit.

### Relecture et corrections

J'ai relu tout le code généré et j'ai corrigé :

- **les commentaires** : j'en ai supprimé ou raccourci certains, trop longs ou inutiles ;
- **les visibilités** : j'ai vérifié que chaque attribut et chaque méthode n'est pas plus visible que nécessaire. Par exemple, `GetPlayers()` exposait la liste privée des joueurs : je l'ai supprimé. Le `get` de l'armurerie dans `Spaceship` est maintenant privé, et une méthode `Run()` que le sujet ne demandait pas a été retirée ;
- **les bugs** et quelques éléments de code ajoutés alors que le sujet ne les demandait pas.

Je suis capable d'expliquer chaque partie du code rendu.

---

## TP2 (S01E02 – « Héritages et interfaces »)

### Ce que j'ai codé moi-même

J'ai écrit seul la partie 0 et **presque toute la partie 1** :

- ajout des membres demandés dans `ISpaceship` (`BelongsToPlayer`, `TakeDamages`, `RepairShield`, `ShootTarget`, `ReloadWeapons`) ;
- passage de `Spaceship` en classe abstraite, `ReloadWeapons`, `RepairShield`, `TakeDamages` et `ShootTarget` (virtual) ;
- création des classes filles `Dart`, `BWings`, `Rocinante` et `ViperMKII` avec leurs caractéristiques (appel de `base(...)`) et leurs armes ;
- vaisseau par défaut du joueur remplacé par un `ViperMKII` ;
- constructeur de copie `Weapon(Weapon model)` et équipement des vaisseaux avec des copies des armes de l'armurerie.

Il me restait les comportements propres à chaque vaisseau (1.a à 1.d) : mon `ShootTarget` du Dart ne compilait pas.

### Ce qui a été développé par l'IA

Par manque de temps pour tout faire à la main, **le développement à partir de la fin du point 1 a été réalisé par Claude Code** :

- **fin de la partie 1** : comportements spécifiques des vaisseaux (Dart et B-Wings ignorent le rechargement de leurs armes `Direct` / `Explosive`, esquive du Rocinante dans sa propre version de `TakeDamages`, ViperMKII qui ne tire qu'avec une arme prête choisie au hasard, `BelongsToPlayer` vrai pour le ViperMKII) ;
- **partie 2** : interface `IAbility` et vaisseau `F18` (explosion au contact du joueur) ;
- **partie 3** : liste d'ennemis, `Init()`, `PlayRound()` (ordre de jeu, rechargement, réparation des boucliers, aptitudes spéciales, tirs), boucle de jeu dans `Main()` et affichage du déroulement de la partie ;
- **partie 4** : vaisseau `Tardis`, injection d'un objet `Random` dans les classes pour pouvoir tester le hasard, et projet de tests unitaires xUnit (dossier `Tests`).

L'IA a également relu et corrigé le code que j'avais écrit pour la partie 1 :

- **bug dans `TakeDamages`** : quand les dégâts étaient exactement égaux au bouclier, ils étaient retirés à la structure et le bouclier restait intact. La méthode a été simplifiée (le bouclier absorbe ce qu'il peut, le reste va à la structure) ;
- **`ShootTarget`** inflige maintenant le **total** des dégâts en un seul appel à `TakeDamages`, comme le demande le sujet (sinon le Rocinante aurait eu une esquive par arme au lieu d'une par tir) ;
- **`BelongsToPlayer`** n'était jamais initialisé (toujours faux) : c'est maintenant une propriété `virtual` redéfinie par le `ViperMKII` ;
- **factorisation** : la recherche d'une arme dans l'armurerie et la création de sa copie, répétées dans chaque vaisseau, sont regroupées dans une méthode `AddWeaponFromArmory` de `Spaceship`. De même, Dart et B-Wings ne redéfinissent pas tout `ShootTarget` mais seulement une petite méthode `IgnoresReloadOf(weapon)` ;
- l'ancien `Main()` du TP1, qui ajoutait des armes au vaisseau du joueur, a été remplacé : le ViperMKII a déjà ses 3 armes, donc il plantait.

### Relecture

J'ai relu l'ensemble du code produit par l'IA afin de comprendre son fonctionnement : l'héritage et la redéfinition (`virtual` / `override`, `base(...)`), l'utilisation de l'interface `IAbility` avec `is`, le déroulement d'un tour de jeu et le principe des tests avec un `Random` à graine fixe. Je suis capable d'expliquer chaque partie du code rendu.

---

## TP3 (S01E03 – « Fichiers, lambdas et tests »)

### Ce qui a été développé par l'IA

Le TP3 a été implémenté par **Claude Code**, à partir du sujet et du chapitre 3 du cours (expressions régulières, attributs, tests unitaires, singleton) :

- **partie 1** : classe `WeaponImporter` (lecture du fichier, fréquence des mots dans un `Dictionary`, longueur minimale et liste noire configurables, création des armes, `FileNotFoundException` interceptée), méthode d'extension de normalisation avec `Regex.Replace` (dossier `Extends`), `Armory` transformée en singleton (`Lazy<T>`, constructeur privé), fonctions des 5 meilleures armes avec des lambdas, et projet de tests MSTest (dossier `MSTests`) ;
- **partie 2** : menus de navigation (joueurs, vaisseau, armurerie, lancement d'une partie avec le joueur courant), `Main(string[] args)` qui importe le fichier passé en argument, saisies sécurisées avec `int.TryParse`, et réponse à la question sur la suppression du joueur courant (en commentaire) ;
- **partie 3** : ajout, modification et suppression d'une arme de l'armurerie, réponse à la question sur l'effet sur les vaisseaux équipés (en commentaire), et méthode d'extension générique `Top<T>`.

Point à noter : la méthode d'extension s'appelle `NormalizeText` et non `Normalize`, car `string` possède déjà une méthode `Normalize()` qui serait appelée à la place de la méthode d'extension (explication en commentaire dans le code).

### Corrections demandées

La première version produite par l'IA contenait des éléments que le sujet ne demandait pas. Je lui ai demandé de les corriger pour respecter le sujet :

- une classe `Battle` séparée : la boucle de jeu est revenue dans `SpaceInvaders` ;
- un fichier `AssemblyInfo.cs` (attribut `InternalsVisibleTo`) : la méthode `Armory.Clear()` utilisée par les tests est simplement publique ;
- un dossier `UI` (classes `Menu` et `ConsoleInput`) : les saisies et l'affichage des menus sont des méthodes privées de `SpaceInvaders` ;
- un fichier texte d'exemple et un fichier `launchSettings.json` ;
- des validations et des comportements « bonus » (contrôles des paramètres dans `Weapon`, `WeaponImporter` et `Top<T>`, choix automatique du joueur courant, import de plusieurs fichiers au lancement...).

### Compréhension

Je comprends le code implémenté pour ce TP.
