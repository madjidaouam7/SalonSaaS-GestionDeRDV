# SalonSaaS

[🇫🇷 Français](README.md) | [🇬🇧 English](README.en.md)

**SalonSaaS** is a SaaS application for online appointment booking and business management, designed for hair salons, barbershops, and beauty institutes.

The platform allows each business to manage its daily operations through a dedicated owner dashboard while providing customers with a public interface to browse services and book appointments online.

## Live Demo

The application is deployed on **Render**, using its free hosting services for both the backend and frontend.

- **Web Application:** https://salonsaas-web.onrender.com
- **REST API:** https://salonsaas-api.onrender.com
- **Example Public Salon Page:** https://salonsaas-web.onrender.com/salon/madjid-barber

> **Important – Free Hosting:** Render's free services may spin down after a period of inactivity. The first request may therefore take some time while the services start up. It is recommended to access the API first and wait for it to become available before opening the Web Application.
>
> The SQLite database used in this demo environment relies on ephemeral storage. Data may be lost when the service restarts or is redeployed.

## Main Features

### Owner Dashboard

- Owner registration and authentication.
- Automatic salon creation upon registration.
- Salon information management.
- Salon publishing and unpublishing.
- Custom salon slug and public URL management.
- Service category and service management.
- Employee management.
- Salon and employee working schedule management.
- Exceptional closures and employee time-off management.
- Appointment management.
- Dashboard for monitoring daily business activity.

### Customer Booking

- Access to a public salon page through a custom URL.
- Browse service categories and available services.
- Select one or more services.
- Choose an employee.
- View available appointment slots based on salon and employee schedules.
- Select a date and time.
- Enter customer contact information.
- Submit a booking with immediate confirmation.

### Architecture and Security

- Multi-tenant architecture: each owner manages their own establishment.
- JWT authentication with refresh tokens.
- Role-based authorization.
- Clean Architecture.
- CQRS with MediatR.
- Data validation with FluentValidation.
- Centralized API exception handling.

## Technologies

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

**Deployment**
- Render
- GitHub

## Project Structure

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
├── README.md
└── README.en.md
```

## Local Installation and Setup

### Prerequisites

- .NET 10 SDK
- Node.js
- npm
- Angular CLI

### 1. Backend – API

From the project root directory:

```bash
dotnet restore
dotnet run --project src/SalonSaaS.Api
```

The API will be available at:

`http://localhost:5211`

### 2. Frontend – Angular

**After starting the API**, open a second terminal:

```bash
cd src/SalonSaaS.Web
npm install
npm start
```

The Web Application will be available at:

`http://localhost:4200`

> **Startup order:** Start the backend API first, then launch the Angular frontend in a separate terminal so that the Web Application can communicate with the backend.

### Configuration

The local database connection, JWT security keys, and other required application settings must be configured before running the project.

Never commit secrets or sensitive configuration values to the GitHub repository.

## Deployment

The project uses two separate services on Render:

| Service | URL |
|---|---|
| Backend API | https://salonsaas-api.onrender.com |
| Angular Frontend | https://salonsaas-web.onrender.com |

Deployment is connected to GitHub. Pushing changes to the configured branch automatically triggers a new deployment when Render Auto-Deploy is enabled.

## Project Status

SalonSaaS currently provides a **functional MVP deployed online**.

The main salon management features and the complete public appointment booking workflow are available.

Development is ongoing, with further improvements planned for the user interface, booking experience, architecture, and business features.

---

**SalonSaaS — Simplify your salon management and online appointment booking.**