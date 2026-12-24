# CartWise

CartWise compares grocery prices across Blinkit, Zepto, Swiggy Instamart and BigBasket, and works out the cheapest way to buy a whole shopping list after delivery and small-cart fees.

It is a full-stack project built with ASP.NET Core 8, SQL Server and Angular 17.

![Price comparison table with the cheapest app highlighted for each item](docs/screenshots/compare.png)

> CartWise uses sample prices, not live ones. It is a learning project and is not connected to any of these companies.

## Features

- **Compare prices:** search items, filter by category, and see all four apps side by side with the cheapest one highlighted.
- **Shopping list optimizer:** shows the cheapest app for each item, the cheapest single app for the whole list, and the best split across two apps when that saves money after fees.
- **Price history:** a 30-day line chart for every item.
- **Price drop alerts:** set a target price and get a notification when any app goes below it.
- **Admin screen:** add and edit items and their prices.
- **Accounts:** register and log in with JWT. Prices can change by pincode.

## Screenshots

### Shopping list

Here, splitting the order saves ₹27 even after paying two delivery fees.

![Shopping list with a two-app split that is cheaper than any single app](docs/screenshots/shopping-list.png)

### Price history and alerts

![Line chart of 30 days of prices for one item in four apps](docs/screenshots/price-history.png)

![Alerts page with a price drop notification and two watched items](docs/screenshots/alerts.png)

### Admin

![Form to edit an item and its price in each app](docs/screenshots/admin.png)

### On a phone

<p>
  <img src="docs/screenshots/mobile-compare.png" width="240" alt="Price comparison on a phone">
  <img src="docs/screenshots/mobile-shopping-list.png" width="240" alt="Shopping list totals on a phone">
  <img src="docs/screenshots/mobile-price-history.png" width="240" alt="Price history chart on a phone">
</p>

### API

![Swagger page listing the API endpoints](docs/screenshots/swagger.png)

## Tech stack

| Part | Used |
|---|---|
| Backend | ASP.NET Core 8 Web API, Entity Framework Core 8, SQL Server LocalDB |
| Frontend | Angular 17 (standalone components, signals), Angular Material, Chart.js |
| Security | JWT, hashed passwords, User and Admin roles |
| Tests | xUnit, EF Core InMemory |

## Setup

### You need

- Windows with [SQL Server LocalDB](https://learn.microsoft.com/sql/database-engine/configure-windows/sql-server-express-localdb). It also comes with Visual Studio.
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0), version 8.0.400 or newer
- [Node.js](https://nodejs.org/) 20.9 or newer. Angular 17 officially supports up to version 20. Version 24 also works, but shows a warning.

To use another SQL Server, change `DefaultConnection` in `backend/CartWise.Api/appsettings.Development.json`.

### 1. Get the code

```powershell
git clone https://github.com/AnkurMandal/CartWise.git
cd CartWise
```

### 2. Create a signing key for login tokens (only once)

```powershell
powershell -ExecutionPolicy Bypass -File scripts/set-jwt-key.ps1
```

This saves a random key in .NET user secrets on your computer, so it never ends up in Git.

### 3. Start the API

```powershell
dotnet run --project backend/CartWise.Api
```

The first start creates the `CartWiseDb` database and fills it with 50 items, their prices and 30 days of price history. You can try the API at http://localhost:5235/swagger.

### 4. Start the website

In a second terminal, from the `CartWise` folder:

```powershell
npm --prefix frontend ci
npm --prefix frontend start
```

Open http://localhost:4200.

### 5. Log in

Sign up for a normal account on the website. To use the admin screen, log in with the demo admin from `AdminUser` in `backend/CartWise.Api/appsettings.Development.json`. That account is only created in development.

**To see an alert work:** set an alert on an item, then lower its price below your target in **Manage items**. The bell shows a new notification within about a minute.

### Run the tests

```powershell
dotnet test
```

The 27 tests cover the shopping list optimizer, the alert rules and the daily price job.

### Common problems

| Problem | Fix |
|---|---|
| `Jwt:Key is missing or shorter than 32 bytes` | Do step 2, then start the API again. |
| The API cannot connect to SQL Server | Run `sqllocaldb start MSSQLLocalDB`, then start the API again. |
| The website cannot load prices | Check that the API is running on port 5235. |

## How it works

```mermaid
flowchart LR
    UI[Angular website] -->|HTTP + JWT| C[Controllers]
    C --> S[Services]
    S --> R[Repositories]
    R --> DB[(SQL Server)]
    S --> P[IPriceProvider]
    W[Background worker] --> P
    W --> R
    P --> R
```

- **Controllers** handle HTTP, **services** hold the rules, and **repositories** are the only place that queries the database. DTOs keep database entities out of the API responses.
- **`ErrorHandlingMiddleware`** turns every error into the same JSON format, so controllers need no `try/catch`.
- **`IPriceProvider`** is where prices come from. Today it reads the database.
- **`PriceMonitorWorker`** runs inside the API: every hour, or every 30 seconds in development. It saves the day's prices and then checks the alerts. An alert fires once and then switches off.

### The shopping list optimizer

Buying each item from its cheapest app is not always the cheapest order. Every app adds a delivery fee, and also a small-cart fee when the order is below its minimum value. Sometimes it is worth paying ₹2 more for an item to avoid a ₹20 fee.

For each pair of apps, the optimizer goes through the list item by item and tries both apps. When two plans reach the same subtotals, it keeps only the cheaper one. This is dynamic programming, and it avoids checking all 2ⁿ combinations. A split is shown only if it beats the best single app.

The code is in [`CartOptimizer.cs`](backend/CartWise.Api/Services/CartOptimizer.cs) and its tests are in [`CartOptimizerTests.cs`](backend/CartWise.Tests/CartOptimizerTests.cs).

## Project structure

```text
backend/
  CartWise.Api/
    Controllers/      HTTP endpoints
    Services/         business rules, optimizer, price provider
    Repositories/     database queries
    BackgroundJobs/   daily prices and alert checks
    Entities/, Dtos/  database tables and API models
    Data/             DbContext, migrations and sample data
  CartWise.Tests/     unit tests
frontend/src/app/
  core/               API services, login, route guards
  features/           one folder per screen
  shared/             components used by more than one screen
scripts/              setup script
```

## Future scope: live prices

Prices are sample data today. A live version would need an official or partner price source, since scraping the apps could break their terms. The code is ready for one:

- **Live prices:** write a new class that implements `IPriceProvider`, for example for a partner API, and change one line in `Program.cs`. The comparison, optimizer, price history and alerts would all use it without changes.
- **Caching:** keep live prices for a few minutes, so the app stays fast and does not call the source too often.
- **Email or push notifications** for price drops, in addition to the bell in the app.
- **Refresh tokens and rate limiting**, before running it in production.
