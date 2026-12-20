# SalonSaaS

[🇫🇷 Français](README.md) | [🇬🇧 English](README.en.md)

**SalonSaaS** est une application SaaS de gestion et de réservation en ligne destinée aux salons de coiffure, barbershops et instituts de beauté.

La plateforme permet à chaque établissement de gérer son activité depuis un espace propriétaire et de proposer à ses clients une interface publique pour réserver leurs prestations en ligne.

## Démonstration en ligne

L'application est déployée sur **Render**, avec un hébergement gratuit pour le backend et le frontend.

- **Application Web :** https://salonsaas-web.onrender.com
- **API REST :** https://salonsaas-api.onrender.com
- **Exemple de page publique :** https://salonsaas-web.onrender.com/salon/madjid-barber

> **Important – Hébergement gratuit :** les services Render gratuits peuvent être mis en veille après une période d'inactivité. Le premier accès peut donc nécessiter un délai de démarrage, notamment pour l'API. Il est recommandé d'ouvrir d'abord l'API et d'attendre son démarrage avant d'accéder à l'application Web.
>
> La base de données SQLite utilisée dans cet environnement de démonstration repose sur un stockage éphémère. Les données peuvent être perdues lors d'un redémarrage ou d'un redéploiement du service.

## Fonctionnalités principales

### Espace propriétaire

- Inscription et authentification des propriétaires.
- Création automatique d'un salon lors de l'inscription.
- Gestion des informations générales du salon.
- Publication et dépublication du salon.
- Gestion du slug et du lien public personnalisé.
- Gestion des catégories et des prestations.
- Gestion des employés.
- Gestion des horaires de travail du salon et des employés.
- Gestion des fermetures exceptionnelles et des absences.
- Consultation et gestion des rendez-vous.
- Tableau de bord pour le suivi de l'activité quotidienne.

### Espace client

- Accès à la page publique du salon via une URL personnalisée.
- Consultation des catégories et des prestations.
- Sélection des prestations souhaitées.
- Choix d'un employé.
- Consultation des disponibilités en fonction des horaires du salon et des employés.
- Sélection d'une date et d'un créneau disponible.
- Saisie des coordonnées du client.
- Création et confirmation immédiate de la réservation.

### Architecture et sécurité

- Architecture multi-tenant : chaque propriétaire dispose de son propre établissement.
- Authentification avec JWT et Refresh Tokens.
- Gestion des autorisations et des rôles.
- Séparation des responsabilités avec Clean Architecture.
- CQRS avec MediatR.
- Validation des données avec FluentValidation.
- Gestion centralisée des erreurs API.

## Technologies utilisées

**Backend**
- C#
- ASP.NET Core Web API
- .NET 10
- Entity Framework Core
- MediatR
- FluentValidation
- SQLite
- JWT Authentication

**Frontend**
- Angular 21
- TypeScript
- HTML
- SCSS

**Déploiement**
- Render
- GitHub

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

## Installation et lancement en local

### Prérequis

- .NET 10 SDK
- Node.js
- npm
- Angular CLI

### 1. Backend – API

Depuis la racine du projet :

```bash
dotnet restore
dotnet run --project src/SalonSaaS.Api
```

L'API est accessible localement sur :

`http://localhost:5211`

### 2. Frontend – Angular

**Après avoir démarré l'API**, ouvrir un deuxième terminal :

```bash
cd src/SalonSaaS.Web
npm install
npm start
```

L'application Web est accessible sur :

`http://localhost:4200`

> **Ordre de démarrage :** l'API doit être lancée en premier, puis le frontend Angular dans un deuxième terminal afin que l'application Web puisse communiquer avec le backend.

### Configuration

La configuration locale de la base de données, des clés de sécurité JWT et des paramètres de connexion doit être renseignée avant le lancement.

Ne jamais publier les secrets ou les informations sensibles dans le dépôt GitHub.

## Déploiement

Le projet utilise deux services distincts sur Render :

| Service | URL |
|---|---|
| Backend API | https://salonsaas-api.onrender.com |
| Frontend Angular | https://salonsaas-web.onrender.com |

Le déploiement est connecté au dépôt GitHub. Les modifications poussées sur la branche configurée déclenchent automatiquement un nouveau déploiement lorsque l'option Auto-Deploy est activée sur Render.

## État du projet

SalonSaaS dispose actuellement d'un **MVP fonctionnel et déployé en ligne**.

Les principales fonctionnalités de gestion d'un salon ainsi que le parcours complet de réservation publique sont disponibles.

Le projet continue d'évoluer avec des améliorations de l'interface utilisateur, de l'expérience de réservation, de l'architecture et des fonctionnalités métier.

---

**SalonSaaS — Simplifiez la gestion de votre salon et vos réservations en ligne.**