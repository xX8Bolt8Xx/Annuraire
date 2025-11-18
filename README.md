# Application WPF - Gestion Salariés

## Description

Application WPF .NET 8 pour la gestion d'un annuaire de salariés. L'application permet de rechercher, consulter, créer, modifier et supprimer des salariés, ainsi que de gérer les sites et services associés.

## Prérequis

- .NET 8 SDK
- SQLite (inclus via Entity Framework Core)

## Installation et Exécution

### Restaurer les dépendances

```bash
dotnet restore
```

### Compiler le projet

```bash
dotnet build
```

### Lancer l'application

```bash
dotnet run
```

## Base de données

L'application utilise une base de données SQLite locale : `wpf_dashboard.db`

La base de données est automatiquement créée et initialisée au premier lancement de l'application avec des données de test.

## Compte administrateur

Pour accéder aux fonctionnalités d'administration (création, modification, suppression), utilisez les identifiants suivants :

- **Identifiant** : admin@exemple.com
- **Mot de passe** : admin123

## Pages de l'application

### Page d'accueil (HomePage)
- Recherche de salariés par nom
- Filtrage par site
- Filtrage par service
- Affichage de la liste des résultats
- Double-clic sur un salarié pour voir les détails

### Page de connexion (LoginPage)
- Formulaire d'authentification
- Accessible via le bouton "Connexion" ou le raccourci **Ctrl + Shift + L**

### Page de détail d'un salarié (UserDetailPage)
- Affichage des informations complètes d'un salarié
- Boutons de modification et suppression (si connecté)

### Page de gestion des salariés (UsersCrudPage)
- Liste de tous les salariés
- Bouton de création d'un nouveau salarié
- Double-clic sur un salarié pour le modifier
- Accessible uniquement si connecté

### Page de gestion des sites (SitesCrudPage)
- Liste de tous les sites
- Création, modification et suppression de sites
- Accessible uniquement si connecté

### Page de gestion des services (ServicesCrudPage)
- Liste de tous les services
- Création, modification et suppression de services
- Accessible uniquement si connecté

## Tests manuels

### 1. Lancement et page d'accueil
- Lancer l'application
- Vérifier que la page d'accueil s'affiche avec la liste des salariés

### 2. Recherche
- Entrer un nom dans le champ de recherche
- Cliquer sur "Valider"
- Vérifier que les résultats sont filtrés

### 3. Filtre par site
- Sélectionner un site dans la liste déroulante
- Cliquer sur "Valider"
- Vérifier que seuls les salariés du site sélectionné sont affichés

### 4. Filtre par service
- Sélectionner un service dans la liste déroulante
- Cliquer sur "Valider"
- Vérifier que seuls les salariés du service sélectionné sont affichés

### 5. Détail d'un salarié
- Double-cliquer sur un salarié dans la liste
- Vérifier que la page de détail s'affiche avec toutes les informations
- Vérifier que les boutons "Modifier" et "Supprimer" ne sont pas visibles (non connecté)

### 6. Raccourci clavier Ctrl+Shift+L
- Appuyer sur Ctrl+Shift+L
- Vérifier que la page de connexion s'affiche
- Vérifier que le focus est sur le champ Identifiant

### 7. Connexion
- Cliquer sur le bouton "Connexion" dans la barre d'en-tête
- Entrer les identifiants : admin@exemple.com / admin123
- Cliquer sur "Connexion"
- Vérifier que le bouton devient "Se déconnecter"
- Vérifier que les pages de gestion sont accessibles

### 8. CRUD Salariés
- Connecté, cliquer sur "Salariés" dans la barre d'en-tête
- Cliquer sur "Créer un nouveau salarié"
- Remplir le formulaire et enregistrer
- Vérifier que le salarié apparaît dans la liste
- Double-cliquer sur le salarié pour le modifier
- Modifier des informations et enregistrer
- Vérifier que les modifications sont prises en compte
- Cliquer sur "Supprimer"
- Confirmer la suppression
- Vérifier que le salarié est supprimé de la liste

### 9. CRUD Sites
- Connecté, cliquer sur "Sites" dans la barre d'en-tête
- Tester la création, modification et suppression d'un site

### 10. CRUD Services
- Connecté, cliquer sur "Services" dans la barre d'en-tête
- Tester la création, modification et suppression d'un service

### 11. Validations
- Tenter de créer un salarié sans remplir tous les champs obligatoires
- Vérifier que le message d'erreur s'affiche : "Veuillez renseigner tous les champs obligatoires."
- Tenter de créer un salarié avec un email invalide
- Vérifier que le message d'erreur s'affiche : "Adresse email invalide."
- Tenter de se connecter avec des identifiants incorrects
- Vérifier que le message d'erreur s'affiche : "Identifiants invalides."

### 12. Déconnexion
- Cliquer sur "Se déconnecter"
- Vérifier que le bouton redevient "Connexion"
- Vérifier que les pages de gestion redirigent vers la page de connexion

## Architecture

- **Code-behind** : Pas d'utilisation de MVVM
- **Navigation** : Frame + Page
- **Base de données** : SQLite avec Entity Framework Core
- **Authentification** : Service statique AuthService

## Structure du projet

```
Models/
  User.cs
  Site.cs
  Service.cs

Data/
  AppDbContext.cs
  DbSeeder.cs

Services/
  AuthService.cs

Pages/
  HomePage.xaml / .cs
  LoginPage.xaml / .cs
  UserDetailPage.xaml / .cs
  UsersCrudPage.xaml / .cs
  UserFormWindow.xaml / .cs
  SitesCrudPage.xaml / .cs
  SiteFormWindow.xaml / .cs
  ServicesCrudPage.xaml / .cs
  ServiceFormWindow.xaml / .cs

App.xaml / .cs
MainWindow.xaml / .cs
```

## Données de test

L'application est initialisée avec :
- 3 sites : Paris, Lyon, Lille
- 3 services : Informatique, RH, Support
- 10 salariés dont un compte administrateur
