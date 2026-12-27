# Cabinet médical — AbdessattarBouchfira_MVC

Application de gestion d'un cabinet médical : patients, médecins, rendez-vous, consultations, ordonnances et facturation.

## Technologies

- ASP.NET Core MVC et .NET 10
- Entity Framework Core 10
- SQL Server
- ASP.NET Core Identity avec rôles
- Bootstrap 5

## Prérequis

- SDK .NET 10
- SQL Server (LocalDB ou SQL Server Express pour le développement)
- Outils EF Core : `Microsoft.EntityFrameworkCore.Tools` (déjà référencé dans le projet) et l'outil `dotnet-ef` pour les commandes CLI (`dotnet tool install --global dotnet-ef --version 10.0.16`)

## Configuration et lancement

1. Configurez la chaîne `ConnectionStrings:DefaultConnection` dans `AbdessattarBouchfira_MVC/appsettings.Development.json` ou via la configuration d'environnement. Ne placez pas de véritable mot de passe dans un fichier versionné.
2. À la racine du dépôt, restaurez les dépendances et appliquez les migrations déjà présentes :

   ```powershell
   dotnet restore .\AbdessattarBouchfira_MVC\AbdessattarBouchfira_MVC.csproj
   dotnet ef database update --project .\AbdessattarBouchfira_MVC\AbdessattarBouchfira_MVC.csproj
   dotnet run --project .\AbdessattarBouchfira_MVC\AbdessattarBouchfira_MVC.csproj
   ```

3. Pour ajouter les changements du modèle à la base, créez d'abord une migration depuis la console du Gestionnaire de packages Visual Studio, avec `AbdessattarBouchfira_MVC` comme projet par défaut :

   ```powershell
   Add-Migration AjoutValidationsEtFonctionnalites
   Update-Database
   ```

   Aucune migration n'est générée automatiquement par l'application.

## Comptes et rôles

Identity crée au démarrage les rôles `Admin`, `Secretaire` et `Medecin`, ainsi qu'un compte administrateur de démonstration :

- Courriel : `admin@cabinet.ma`
- Mot de passe local de démonstration : `Admin123`

Ce compte est destiné au développement et à la démonstration. Remplacez-le ou désactivez-le avant tout déploiement public.

- **Admin** : gestion des utilisateurs, médecins et spécialités, avec accès aux fonctions de l'application.
- **Secretaire** : gestion des patients, rendez-vous, médicaments et factures.
- **Medecin** : accès aux patients, rendez-vous et consultations, ainsi qu'aux ordonnances.

Le seeder ajoute des données fictives de démonstration seulement lorsque toutes les tables métier sont vides.

## Déploiement

`appsettings.Production.json` contient un modèle Azure SQL sans identifiants réels. Fournissez la vraie chaîne par un fournisseur de configuration sécurisé, par exemple `ConnectionStrings__DefaultConnection` dans les paramètres de l'environnement.

Les migrations au démarrage sont désactivées par défaut. Elles ne s'appliquent qu'en environnement `Production` lorsque `ApplyMigrationsOnStartup` vaut `true` (par exemple `ApplyMigrationsOnStartup=true` dans la configuration de l'hébergeur).

## Structure principale

- `Controllers/` : contrôleurs MVC
- `Data/` : contexte EF Core et seeders
- `Entity/` : entités du domaine
- `Migrations/` : migrations EF Core
- `Services/` : services de statistiques et de facturation
- `ViewModels/` : modèles destinés aux vues
- `Views/` : vues Razor et composants partagés
- `wwwroot/` : ressources statiques, scripts et styles
