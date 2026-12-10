# DriveEasy

DriveEasy est une application web de location de véhicules. Les clients consultent le catalogue, vérifient les disponibilités et réservent en ligne. L'agence gère son parc, ses réservations et ses clients depuis un espace d'administration.

Projet réalisé dans le cadre du module Technologie .NET à l'EMSI (4IIR).

## Fonctionnalités

### Espace client

- Catalogue avec filtres : dates, catégorie, carburant, boîte de vitesses et prix maximum
- Fiche de chaque voiture avec photos et calendrier des disponibilités
- Réservation en ligne avec calcul du prix total
- Suivi et annulation de ses réservations
- Téléchargement du contrat de location en PDF, une fois la réservation confirmée
- Profil : informations personnelles et changement de mot de passe

### Espace administrateur

- Tableau de bord : chiffre d'affaires, taux d'occupation, demandes en attente et graphiques
- Notification en temps réel à chaque nouvelle réservation
- Gestion des réservations : validation, refus, remise des clés et retour du véhicule
- Gestion du parc : ajout, modification, désactivation et suppression des voitures, jusqu'à 4 photos par voiture
- Liste des clients avec leur nombre de réservations et leur total dépensé

### Règles métier

- Une voiture ne peut pas être réservée deux fois sur la même période, même si deux clients réservent au même moment.
- Chaque jour de retard est facturé 1,5 fois le prix journalier.
- L'administrateur gère les réservations mais ne peut pas en faire.

## Technologies

| Domaine | Outils |
|---|---|
| Backend | ASP.NET Core MVC (.NET 8), C# |
| Base de données | MySQL 8.4, Entity Framework Core 8, Pomelo |
| Authentification | ASP.NET Core Identity (rôles Admin et Client) |
| Temps réel | SignalR |
| Interface | Razor, Bootstrap 5, Chart.js, FullCalendar |
| PDF | QuestPDF |

## Installation

### Prérequis

- [SDK .NET 8](https://dotnet.microsoft.com/download/dotnet/8.0)
- [MySQL 8.4](https://dev.mysql.com/downloads/mysql/)
- Une connexion Internet : certaines bibliothèques de l'interface sont chargées depuis un CDN

### 1. Cloner le projet

```bash
git clone https://github.com/houssssssssam/DriveEasy.git
cd DriveEasy/DriveEasy.Web
```

Les commandes suivantes se lancent depuis le dossier `DriveEasy.Web`.

### 2. Préparer MySQL

Démarrez le serveur MySQL. Le projet utilise le port **3307** : si le vôtre écoute sur le port par défaut (3306), adaptez la chaîne de connexion à l'étape suivante.

La base `driveeasy` n'a pas besoin d'être créée à la main.

### 3. Configurer la chaîne de connexion

Le mot de passe MySQL est stocké dans les *user secrets*, en dehors du code source. Remplacez `VOTRE_MOT_DE_PASSE` par le vôtre :

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Port=3307;Database=driveeasy;User=root;Password=VOTRE_MOT_DE_PASSE;"
```

### 4. Appliquer les migrations

Rien à faire : au démarrage, l'application crée la base, applique les migrations et ajoute les données de démonstration.

Pour les appliquer manuellement :

```bash
dotnet tool install --global dotnet-ef --version "8.*"
dotnet ef database update
```

### 5. Lancer l'application

```bash
dotnet run
```

L'application est disponible sur <http://localhost:5111>.

## Comptes de démonstration

Ces comptes sont créés au premier démarrage. Ils sont réservés à un usage local.

| Rôle | Email | Mot de passe |
|---|---|---|
| Admin | `admin@driveeasy.ma` | `Admin@123` |
| Client | `youssef.alami@gmail.com` | `Client@123` |
| Client | `salma.bennani@gmail.com` | `Client@123` |
| Client | `karim.idrissi@gmail.com` | `Client@123` |
| Client | `nadia.elfassi@gmail.com` | `Client@123` |
| Client | `omar.tazi@gmail.com` | `Client@123` |
