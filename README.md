# GestionInventaire

## Présentation du projet

GestionInventaire est une application console
développée en C# avec .NET 10.0 et une base
de données SQLite.

Elle permet de gérer l'inventaire des équipements
des laboratoires d'informatique, notamment la
recherche des équipements, la gestion des prêts
et des retours, le suivi de leur état ainsi que
la consultation de leur historique.

L'application est destinée aux techniciens et
aux professeurs des laboratoires d'informatique.

Ce projet a été réalisé dans le cadre de la
formation en Technologie du génie informatique
au Collège La Cité.

## Fonctionnalités

L'application implémente neuf User Stories,
réparties en trois versions.

### v1.0.0 - Consultation du catalogue

- US01 : Rechercher un équipement.
- US02 : Consulter la fiche d'un équipement.
- US03 : Filtrer les équipements.

### v1.1.0 - Gestion des prêts et des retours

- US04 : Enregistrer un prêt.
- US05 : Consulter les prêts en cours.
- US06 : Enregistrer un retour.

### v1.2.0 - Suivi et historique des équipements

- US07 : Modifier l'état d'un équipement.
- US08 : Signaler un équipement défectueux.
- US09 : Consulter l'historique d'un équipement.

## Technologies utilisées

- **Langage de programmation :** C#
- **Framework :** .NET 10.0
- **Type d'application :** Application console
- **Base de données :** SQLite
- **Package NuGet :** Microsoft.Data.Sqlite (11.0.1)
- **Environnement de développement :** Visual Studio
- **Gestion de versions :** Git
- **Hébergement du code source :** GitHub
- **Modélisation :** UML

## Installation

### Prérequis

- SDK .NET 10.0
- Git
- Visual Studio (facultatif)

### Installation du projet

1. Cloner le dépôt GitHub :

   ```bash
   git clone https://github.com/YassineFarhani/GestionInventaire
   ```

2. Accéder au dossier du projet.
   ```bash
   cd GestionInventaire
   ```

3. Restaurer les dépendances NuGet :

   ```bash
   dotnet restore
   ```

4. Compiler le projet :

   ```bash
   dotnet build
   ```

5. Exécuter l'application :

   ```bash
   dotnet run
   ```

## Utilisation

Après le lancement de l'application, l'utilisateur
peut accéder aux différentes fonctionnalités à
partir du menu de la console.

L'application permet de :

- Rechercher et consulter les équipements.
- Filtrer les équipements par catégorie ou par état.
- Enregistrer les prêts et les retours.
- Consulter les prêts en cours.
- Modifier l'état des équipements selon les droits
  de l'utilisateur.
- Signaler un équipement défectueux.
- Consulter l'historique des équipements.

L'utilisateur sélectionne une option du menu et
suit les instructions affichées dans la console.

## Gestion de la base de données

L'application utilise SQLite pour assurer la
persistance des données.

Le fichier de base de données est nommé
`GestionInventaire.db`.

La base de données permet de stocker les informations
relatives aux équipements, aux catégories, aux
étudiants, aux utilisateurs, aux prêts, aux
signalements et aux changements d'état.

Les fichiers de base de données (*.db) sont exclus
du dépôt GitHub à l'aide du fichier `.gitignore`.

Cette exclusion permet de conserver uniquement
le code source et les fichiers nécessaires au
développement de l'application dans le dépôt GitHub.

### Initialisation de la base de données

Au démarrage de l'application, les méthodes suivantes
sont appelées automatiquement :

- `Database.Initialiser()` : initialisation de la
  base de données SQLite.
- `DatabaseSeeder.InsererDonnees()` : insertion
  des données initiales.

Ces opérations sont effectuées avant l'affichage
du menu principal de l'application.

## Structure du projet

```text
GestionInventaire/
├── Data/
│   ├── Database.cs
│   └── DatabaseSeeder.cs
├── Models/
│   ├── Categorie.cs
│   ├── ChangementEtat.cs
│   ├── Equipement.cs
│   ├── Etudiant.cs
│   ├── Pret.cs
│   ├── Professeur.cs
│   ├── Signalement.cs
│   ├── Technicien.cs
│   └── Utilisateur.cs
├── Services/
│   ├── EquipementService.cs
│   └── PretService.cs
├── .gitignore
├── GestionInventaire.csproj
├── GestionInventaire.slnx
├── Program.cs
└── README.md
```

### Description des composants

- **Data/** : gestion de la base de données SQLite
  et des données initiales.
- **Models/** : classes métier issues du diagramme
  de classes UML.
- **Services/** : logique métier liée à la gestion
  des équipements et des prêts.
- **Program.cs** : point d'entrée de l'application.
- **GestionInventaire.csproj** : configuration du
  projet et de ses dépendances.
- **GestionInventaire.slnx** : fichier de solution
  Visual Studio.
- **.gitignore** : configuration des fichiers
  exclus du suivi Git.


## Historique des versions

Le développement du projet est organisé en trois
versions successives.

### v1.0.0 - Consultation du catalogue

- US01 : Rechercher un équipement.
- US02 : Consulter la fiche d'un équipement.
- US03 : Filtrer les équipements.

### v1.1.0 - Gestion des prêts et des retours

- US04 : Enregistrer un prêt.
- US05 : Consulter les prêts en cours.
- US06 : Enregistrer un retour.

### v1.2.0 - Suivi et historique des équipements

- US07 : Modifier l'état d'un équipement.
- US08 : Signaler un équipement défectueux.
- US09 : Consulter l'historique d'un équipement.

## Auteur

**Yassine Farhani**

- Formation : Technologie du génie informatique
- Établissement : Collège La Cité, Ottawa
- Cours : Analyse et conception systèmes
- Année : 2026
- GitHub : [YassineFarhani](https://github.com/YassineFarhani)

Ce projet a été réalisé dans le cadre d'une évaluation
portant sur la conception, le développement et la
gestion de versions d'une application informatique.
