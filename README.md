# SalonSaaS

**SalonSaaS** est une application SaaS de gestion et de réservation en ligne destinée aux salons de coiffure, barbershops et instituts de beauté.

La plateforme permet à chaque établissement de gérer son activité depuis un espace propriétaire et de proposer à ses clients une interface publique pour réserver leurs prestations en ligne.

## Fonctionnalités principales

### Espace propriétaire
- Gestion des informations et de la publication du salon.
- Gestion des catégories et des prestations.
- Gestion des employés.
- Gestion des horaires de travail.
- Gestion des fermetures et des absences.
- Gestion des rendez-vous.
- Création et suivi des réservations.

### Espace client
- Accès à la page publique du salon.
- Consultation des prestations.
- Choix d'un employé.
- Consultation des disponibilités.
- Sélection d'une date et d'un créneau.
- Réservation en ligne avec confirmation.

### Architecture et sécurité
- Architecture multi-tenant.
- Authentification avec JWT et Refresh Tokens.
- Séparation des responsabilités avec Clean Architecture.
- CQRS avec MediatR.
- Validation des données avec FluentValidation.

## Technologies utilisées

**Backend**
- C#
- ASP.NET Core Web API
- .NET 10
- Entity Framework Core
- MediatR
- FluentValidation
- SQLite

**Frontend**
- Angular 21
- TypeScript
- HTML / SCSS

## Architecture du projet

```text
SalonSaaS/
│
├── src/
│   ├── SalonSaaS.Api/
│   ├── SalonSaaS.Application/
│   ├── SalonSaaS.Domain/
│   ├── SalonSaaS.Infrastructure/
│   └── SalonSaaS.Web/
│
├── SalonSaaS.sln
└── README.md
```

## Installation et lancement

### Prérequis
- .NET 10 SDK
- Node.js
- npm
- Angular CLI

### Backend

```bash
dotnet restore
dotnet run --project src/SalonSaaS.Api
```

L'API est accessible localement sur :

`http://localhost:5211`

### Frontend

Dans un autre terminal :

```bash
cd src/SalonSaaS.Web
npm install
npm start
```

L'application Angular est accessible sur :

`http://localhost:4200`

La configuration locale de la base de données et des clés de sécurité doit être renseignée avant le lancement.

## État du projet

Le projet dispose actuellement d'un MVP fonctionnel comprenant la gestion du salon et le parcours complet de réservation publique.

Des améliorations visuelles, des fonctionnalités complémentaires et la préparation au déploiement sont encore prévues.

---

**SalonSaaS — Simplifiez la gestion de votre salon et vos réservations en ligne.**