# Marriage Arranger (Matchmaker) Platform

[![.NET](https://img.shields.io/badge/.NET-10-informational?logo=.net&logoColor=white&color=512bd4)](https://dotnet.microsoft.com/)
[![Flutter](https://img.shields.io/badge/Flutter-⸱-02569B?logo=flutter)](https://flutter.dev/)
[![Angular](https://img.shields.io/badge/Angular-⸱-DD0031?logo=angular&logoColor=white)](https://angular.io/)
[![Dart](https://img.shields.io/badge/Dart-⸱-0175C2?logo=dart&logoColor=white)](https://dart.dev/)
[![TypeScript](https://img.shields.io/badge/TypeScript-⸱-3178C6?logo=typescript&logoColor=white)](https://www.typescriptlang.org/)
[![PostgreSQL](https://img.shields.io/badge/PostgreSQL-⸱-336791?logo=postgresql&logoColor=white)](https://www.postgresql.org/)
[![Entity Framework Core](https://img.shields.io/badge/Entity%20Framework-Core-512bd4)](https://docs.microsoft.com/ef/)
[![SignalR](https://img.shields.io/badge/SignalR-RealTime-1f425f)](https://dotnet.microsoft.com/apps/aspnet/signalr)
[![PdfSharpCore](https://img.shields.io/badge/PdfSharpCore-PDF-lightgrey)](https://github.com/ststeiger/PdfSharpCore)

A comprehensive digital platform for professional matchmakers to register candidates, manage profiles, calculate astrological/compatibility matches, coordinate meetings, and track proposals.

---

## Table of Contents

- [Project Architecture](#-project-architecture)
- [Features](#-features-implemented)
- [Getting Started](#-getting-started)
  - [Prerequisites](#-prerequisites)
  - [Database Setup](#-database-setup)
  - [Backend Startup](#-backend-startup)
  - [Website Startup](#-website-startup)
  - [Mobile App Startup](#-mobile-app-startup)
- [Contributing](#-contributing)
- [License](#-license)

---

## 🏗 Project Architecture

The workspace is divided into three primary components:

1. **Backend (.NET 10 API)**
   - Implemented using Clean Architecture patterns (Domain, Application, Infrastructure, API).
   - Domain entities: `User`, `Profile`, `Proposal`, `Payment`, `Meeting`, `Message`.
   - Infrastructure: Entity Framework Core with PostgreSQL, PDF receipt generation via PdfSharpCore, and simulated third-party services for payments and notifications.
   - API / Hubs: REST controllers and real-time SignalR hub (`ChatHub`) for instant chat communication.

2. **Website (Angular)**
   - Responsive member and admin dashboards built with Angular.
   - Real-time messaging (SignalR client), payments list & gateway emulation, interactive matchmaking grid showing computed compatibility scores and Guna horoscope results.

3. **Mobile App (Flutter)**
   - Cross-platform client dashboard for match discovery and admin proposal monitoring.

---

## 🛠 Features Implemented

- Real-time messaging powered by ASP.NET Core SignalR.
- Smart matchmaking: in-memory compatibility scoring based on education, religion, age, caste, height, and income preferences.
- Astrology matching: deterministic Guna compatibility score calculation (out of 36 points).
- Payment receipts: PDF generation with PdfSharpCore.
- Security: JWT authentication protecting secure routes.

---

## 🚀 Getting Started

### Prerequisites

- .NET 10 SDK
- Node.js & npm
- Flutter SDK
- PostgreSQL

### Database Setup

The schema is created by EF Core migrations (`backend/ArrangeMarriage.Infrastructure/Persistence/Migrations`). `docs/database_schema.sql` is generated from them, so all three ways below produce the same database. Create an empty PostgreSQL database first:

```bash
createdb ArrangeMarriageDb
```

Then use **one** of:

1. **Let the API do it (easiest for development).** In `Development` the API applies pending migrations at startup (`Database:MigrateOnStartup`). Just run it, see *Backend Startup*.
2. **Run the SQL script:**

   ```bash
   psql -d ArrangeMarriageDb -f ./docs/database_schema.sql
   ```

3. **Use the EF tool** (pinned in `dotnet-tools.json`):

   ```bash
   dotnet tool restore
   ConnectionStrings__DefaultConnection="Host=localhost;Database=ArrangeMarriageDb;Username=postgres;Password=<password>" \
     dotnet ef database update --project backend/ArrangeMarriage.Infrastructure --startup-project backend/ArrangeMarriage.API
   ```

> **Upgrading from the old hand-written schema?** Earlier versions of `docs/database_schema.sql` created tables the application could not read (different column types and PostgreSQL enum types). Drop and recreate such a database (`dropdb ArrangeMarriageDb && createdb ArrangeMarriageDb`); applying the new schema on top of it will fail with "relation already exists".

#### Changing the schema (for developers)

Change the entity or its mapping (`Persistence/Configurations/`), then add a migration and regenerate the SQL file:

```bash
dotnet ef migrations add <DescriptiveName> \
  --project backend/ArrangeMarriage.Infrastructure --startup-project backend/ArrangeMarriage.API \
  --output-dir Persistence/Migrations
./scripts/generate-schema-sql.sh
```

Commit both. Two tests enforce this: one fails if the model has changes no migration captures, the other if `docs/database_schema.sql` differs from what the migrations generate.

### Backend Startup

1. Navigate to the `backend/` directory.
2. Update the connection string in `ArrangeMarriage.API/appsettings.json` if needed.
3. Restore and build:

```bash
dotnet restore
dotnet build
```

4. Run the API:

```bash
dotnet run --project ArrangeMarriage.API
```

5. Swagger docs: `http://localhost:5000/swagger` (or the URL shown in console).

6. Run the tests (unit tests plus in-process API tests; no database needed):

```bash
dotnet test
```

   To run them against a real PostgreSQL as well (this is what CI does), point `TEST_POSTGRES_CONNECTION` at a server where the user may create databases. Every test class gets its own freshly migrated database, dropped afterwards:

```bash
TEST_POSTGRES_CONNECTION="Host=localhost;Username=postgres;Password=<password>" dotnet test
```

#### Secrets and configuration

- `Database:MigrateOnStartup` (`Database__MigrateOnStartup`) makes the API apply pending migrations when it starts. It is on in `Development` and off everywhere else, where you should apply migrations deliberately (options 2 or 3 above).
- In `Development`, the API uses a throwaway signing key from `appsettings.Development.json`.
- In any other environment you must provide `Jwt__Key` (at least 32 characters). The API refuses to start without it. Use environment variables or `dotnet user-secrets`; never commit real secrets.
- Set `Payments__WebhookSecret` to the shared secret used to sign payment-provider webhooks (HMAC-SHA256 of the raw request body, sent as a hex string in the `X-Signature` header). Without it, `/api/payment/webhook` returns `503`.

#### Access rules

Every route except registration, login and the signed payment webhook needs a bearer token. Beyond that:

| Area | Who may act |
|------|-------------|
| Profile, family details, partner preferences | The profile's owner, or staff. The owner is read from the stored record, never from ids in the request body. |
| Proposals | The sender creates it (never to themselves, and the receiver must exist). The receiver may mark it viewed, accepted or rejected until the matchmaker moves it on; only staff set the later stages. |
| Meetings | Staff schedule them. Only the two people who met (or staff on their behalf) may leave feedback, once each, rated 1 to 5. |
| Payments, receipts, chat history | The person concerned, or staff. |
| Request bodies | Related objects nested in a body (for example a `user` inside a profile) are ignored. Send ids instead. |

### Website Startup

1. Navigate to the `website/` directory.
2. Install dependencies and start dev server:

```bash
npm install
npm run start
```

3. Open: `http://localhost:4200`.

### Mobile App Startup

1. Open the `mobile/` (or `app/`) Flutter project directory.
2. Get packages and run:

```bash
flutter pub get
flutter run
```

---

## Contributing

Contributions are welcome. Please open issues for bugs or feature requests and submit PRs for proposed changes. Add unit/integration tests where appropriate and follow the existing code structure.

---

## License

Add your license here (e.g., MIT). If this repository already has a LICENSE file, update this section accordingly.
