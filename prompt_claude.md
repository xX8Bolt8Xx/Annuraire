# OBJECTIF

Tu dois travailler **dans un projet WPF .NET 8 déjà existant** (C# + XAML, code-behind, SDK-style, avec `<TargetFramework>net8.0-windows</TargetFramework>` ou équivalent).

Ce projet contient déjà au minimum :

- un fichier `.csproj` WPF valide,
- `App.xaml` / `App.xaml.cs`,
- `MainWindow.xaml` / `MainWindow.xaml.cs`.

Ton travail :

1. **Conserver ce projet** (ne pas créer de nouvelle solution / nouveau projet).
2. **Ajouter et/ou modifier** les fichiers nécessaires pour obtenir l’application décrite ci-dessous.
3. Ajouter les **références NuGet** nécessaires (EF Core, SQLite).
4. Rendre l’application **fonctionnelle dès compilation**.

Architecture simple **code-behind** (pas MVVM).  
Navigation via **Frame + Page**.  
Tout en **français** (UI, labels, messages).

---

# CONTRAINTES SUR LE PROJET EXISTANT

- Ne pas créer de nouveau `.csproj` ou de nouvelle solution.
- Travailler dans le **projet WPF actuel**.
- Tu peux :
  - Modifier `App.xaml` / `App.xaml.cs`.
  - Modifier entièrement `MainWindow.xaml` / `MainWindow.xaml.cs` pour intégrer la barre d’en-tête et le Frame.
- Tu dois :
  - Ajouter les dossiers nécessaires (Pages, Models, Data, Services…).
  - Ajouter tous les fichiers manquants listés ci-dessous.
  - Ajouter les packages NuGet requis dans le `.csproj`.

---

# STRUCTURE ATTENDUE (DANS LE PROJET EXISTANT)

À ajouter dans le projet si pas déjà présent :

```
App.xaml
App.xaml.cs
MainWindow.xaml
MainWindow.xaml.cs

Pages/
  HomePage.xaml
  HomePage.xaml.cs
  LoginPage.xaml
  LoginPage.xaml.cs
  UserDetailPage.xaml
  UserDetailPage.xaml.cs
  UsersCrudPage.xaml
  UsersCrudPage.xaml.cs
  UserFormWindow.xaml
  UserFormWindow.xaml.cs
  SitesCrudPage.xaml
  SitesCrudPage.xaml.cs
  SiteFormWindow.xaml
  SiteFormWindow.xaml.cs
  ServicesCrudPage.xaml
  ServicesCrudPage.xaml.cs
  ServiceFormWindow.xaml
  ServiceFormWindow.xaml.cs

Models/
  User.cs
  Site.cs
  Service.cs

Data/
  AppDbContext.cs
  DbSeeder.cs

Services/
  AuthService.cs

README.md
CLAUDE_PROMPT.md   (ce fichier)
```

---

# FONCTIONNEMENT ATTENDU DE L’APPLICATION

## BARRE D’EN-TÊTE (dans MainWindow.xaml)

La fenêtre principale doit contenir :

- Une **barre horizontale en haut**, simple.
- À gauche : un label cliquable avec le nom du site → renvoie à **HomePage**.
- À droite : 3 boutons :
  - `Sites`
  - `Services`
  - `Salaries`
- Si l’utilisateur **n’est pas connecté** : clic sur l’un des trois → redirection vers **LoginPage**.
- Tout à droite : bouton `Connexion`  
  - devient `Se déconnecter` si connecté.

Sous la barre : un **Frame** affichant les pages :

- HomePage (défaut)
- LoginPage
- UserDetailPage
- UsersCrudPage
- SitesCrudPage
- ServicesCrudPage

## RACCOURCI CLAVIER

Dans MainWindow.xaml.cs :
- Intercepter **Ctrl + Shift + L**
- Naviguer vers LoginPage
- Donner le focus au champ Identifiant

---

# NAVIGATION (Frame + Page)

Utiliser un **Frame** dans MainWindow.

- Démarrage → HomePage
- Boutons header :
  - Sites → SitesCrudPage (si connecté)
  - Services → ServicesCrudPage (si connecté)
  - Salaries → UsersCrudPage (si connecté)
  - sinon → LoginPage

Clic utilisateur (dans Home ou CRUD) :
- Ouvre `UserDetailPage`

Pour les formulaires CRUD (création/modification) :
- **Window séparée** :
  - UserFormWindow
  - SiteFormWindow
  - ServiceFormWindow

---

# BASE DE DONNÉES

## Type
- SQLite
- Fichier local dans le dossier du projet : `wpf_dashboard.db`

## Packages NuGet à ajouter

```
Microsoft.EntityFrameworkCore
Microsoft.EntityFrameworkCore.Sqlite
```

Versions compatibles .NET 8 (8.x.x).

## Modèles

### Models/User.cs

```csharp
public class User
{
    public int Id { get; set; }
    public string Nom { get; set; } = null!;
    public string Prenom { get; set; } = null!;
    public string TelephoneFixe { get; set; } = null!;
    public string TelephonePortable { get; set; } = null!;
    public string Email { get; set; } = null!;
    public int SiteId { get; set; }
    public int ServiceId { get; set; }
    public string Password { get; set; } = null!;
    public Site? Site { get; set; }
    public Service? Service { get; set; }
}
```

### Models/Site.cs

```csharp
public class Site
{
    public int Id { get; set; }
    public string Nom { get; set; } = null!;
    public ICollection<User> Users { get; set; } = new List<User>();
}
```

### Models/Service.cs

```csharp
public class Service
{
    public int Id { get; set; }
    public string Nom { get; set; } = null!;
    public ICollection<User> Users { get; set; } = new List<User>();
}
```

## Data/AppDbContext.cs

- Hérite de `DbContext`.
- Configure SQLite.
- Définit DbSet<User>, DbSet<Site>, DbSet<Service>.

## Data/DbSeeder.cs

Méthode :

```csharp
public static void SeedIfEmpty(AppDbContext context)
```

Seed si vide :

- Sites : Paris, Lyon, Lille
- Services : Informatique, RH, Support
- Users (≥10), dont :
  - admin / admin
    - email : admin@exemple.com
    - password : admin123
    - site : Paris
    - service : Informatique

Appelé au démarrage (depuis App.xaml.cs ou MainWindow constructor).

---

# HOME PAGE

Contient :

### Bloc recherche
- TextBox : recherche par nom
- ComboBox Sites :
  - valeurs depuis DB
  - option par défaut : "Tous"
- ComboBox Services :
  - valeurs depuis DB
  - option par défaut : "Tous"
- Bouton Valider → filtre et recharge la liste

### Résultats
- DataGrid (Nom / Prénom / Téléphone Portable)
- Clic sur la ligne → UserDetailPage

---

# LOGIN PAGE

Champs :

- TextBox : Identifiant
- PasswordBox : Mot de passe
- Bouton Connexion

Comportement :

- Si `AuthService.Login()` OK → HomePage + bouton devient Se déconnecter
- Sinon → MessageBox : "Identifiants invalides"

---

# USER DETAIL PAGE

Affiche :

- Nom
- Prénom
- Téléphone Fixe
- Téléphone Portable
- Email
- Service
- Site

Si non connecté → lecture seule  
Si connecté :
- Bouton Modifier → `UserFormWindow` (prérempli)
- Bouton Supprimer → Confirmation + suppression + retour UsersCrudPage

---

# CRUD

## UsersCrudPage
- Bouton Créer → UserFormWindow vide
- DataGrid liste
- Clic ligne → UserFormWindow (édition)
- Accès interdit si non connecté

## SitesCrudPage
- Même logique mais pour `Site`

## ServicesCrudPage
- Même logique mais pour `Service`

---

# FORMULAIRES (WINDOWS)

## UserFormWindow

Champs :

- Nom
- Prénom
- Email
- Téléphone Fixe
- Téléphone Portable
- ComboBox Site
- ComboBox Service

Boutons :

- Enregistrer
- Annuler
- Supprimer (si édition)

Validations :

- Tous champs sauf Fixe obligatoires
- Email doit correspondre à :

```
^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.(com|fr|net|org)$
```

- En cas d’erreur → MessageBox

## SiteFormWindow / ServiceFormWindow

- Champ Nom obligatoire
- Boutons Enregistrer / Annuler / Supprimer

---

# AUTHENTIFICATION (Services/AuthService.cs)

Méthodes :

```csharp
public static bool IsAuthenticated { get; private set; }
public static string? CurrentUserName { get; private set; }

public static bool Login(string username, string password);
public static void Logout();
```

Login = recherche dans DB d’un User correspondant.

Logout = réinitialise les propriétés.

MainWindow doit mettre à jour le bouton Connexion / Se déconnecter.

---

# VALIDATIONS & MESSAGES

Email :

```
^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.(com|fr|net|org)$
```

Messages :

- "Veuillez renseigner tous les champs obligatoires."
- "Adresse email invalide."
- "Identifiants invalides."
- "Voulez-vous vraiment supprimer cet élément ?" (Oui/Non)

---

# README.md

Doit contenir :

1. Description
2. Instructions :

```
dotnet restore
dotnet build
dotnet run
```

3. Mention de la DB `wpf_dashboard.db`
4. Compte admin :

```
admin / admin123
```

5. Liste des pages
6. Tests manuels :
   - Lancer → Home
   - Recherche
   - Détail utilisateur
   - Ctrl+Shift+L
   - Connexion
   - CRUD complet
   - Validations

---

# CLAUDE_PROMPT.md

Créer un fichier contenant **ce prompt complet**.

---

# INSTRUCTION FINALE

Travaille **dans le projet WPF existant**, pas de nouvelle solution.  
Ajoute tous les fichiers listés.  
Modifie MainWindow et App.xaml si nécessaire.  
Ajoute les packages NuGet.  
Rends le projet **fonctionnel immédiatement** sous .NET 8.  

Ne change aucune exigence.  
Ne simplifie rien.  
Respecte strictement les comportements décrits.
