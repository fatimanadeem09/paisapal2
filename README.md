# PaisaPal – Personal Finance Management System

PaisaPal is a Blazor Server application for tracking income and expenses, managing budgets, setting savings goals, and viewing monthly financial reports.

## Technologies
- C# / .NET 10
- Blazor Interactive Server
- Entity Framework Core 10.0.16
- SQL Server LocalDB and SQL Server Management Studio (SSMS)
- Minimal API endpoints

## Requirements
- Visual Studio with the .NET 10 SDK
- SQL Server Express LocalDB
- SQL Server Management Studio

## Use the existing database
The project is configured to connect to your existing database `PaisaPalDb` on `(localdb)\MSSQLLocalDB`.

1. Open SSMS and connect to `(localdb)\MSSQLLocalDB`.
2. Expand Databases and confirm `PaisaPalDb` exists.
3. Open `Database/Setup-PaisaPalDb.sql` and execute it against that LocalDB instance.
4. The script is non-destructive: it does not drop the database or delete existing records. It creates only missing tables and adds default categories only when they are absent.
5. Refresh `PaisaPalDb > Tables` and confirm `Transactions`, `Categories`, `Budgets`, and `SavingsGoals` exist.

If those tables already exist, do not delete them. If your current database has tables with different columns, compare them with the model files in `Models/` before running the application.

## Open and run
1. Extract the ZIP.
2. Open `PaisaPal.sln` in Visual Studio.
3. Allow NuGet restore to complete.
4. Build the solution.
5. Run with F5.

## Connection string
`appsettings.json` contains:

`Server=(localdb)\MSSQLLocalDB;Database=PaisaPalDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True`

Keep the database name `PaisaPalDb` to continue using your existing database.

## Main features
- Dashboard summary
- Income and expense transactions
- Budget planning
- Savings goals and contributions
- Monthly reports

## Backend API
- `GET /api/transactions` – list transactions
- `POST /api/transactions` – add a transaction
- `DELETE /api/transactions/{id}` – delete a transaction
- `GET /api/reports/summary` – current-month totals

Example POST JSON:
```json
{
  "title": "Groceries",
  "amount": 2500,
  "type": "Expense",
  "category": "Food",
  "date": "2026-12-13T00:00:00",
  "description": "Weekly groceries"
}
```

## Architecture
- `Components/` – Blazor pages, layouts, and routing.
- `Models/` – database entities and view models.
- `Services/` – transaction, budget, savings, and report business logic.
- `Data/` – Entity Framework Core DbContext.
- `Database/` – non-destructive SQL setup script.
- `Program.cs` – dependency injection, database connection, API endpoints, and Blazor route mapping.

## NuGet packages
All Entity Framework Core packages are aligned at `10.0.16`. `System.Security.Cryptography.Pkcs` is explicitly pinned to `10.0.16` to avoid the vulnerable `9.0.4` dependency reported in the previous restore.
