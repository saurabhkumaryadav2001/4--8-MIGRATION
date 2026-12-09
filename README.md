# .NET Framework 4.8 → .NET 8 API Migration Lab

This repository contains the same small Employee Management API implemented twice so you can compare legacy ASP.NET Web API 2 on .NET Framework 4.8 with ASP.NET Core 8.

## Folders

- `01-Legacy-DotNet-Framework/`: .NET Framework 4.8, ASP.NET Web API 2, Entity Framework 6, SQL Server LocalDB. Open the solution in Visual Studio on Windows with the .NET Framework 4.8 Developer Pack installed.
- `02-Migrated-DotNet-8/`: ASP.NET Core 8 Web API, EF Core 8, SQL Server. Run using .NET 8 SDK.
- `docs/MIGRATION-GUIDE.md`: side-by-side changes and migration checklist.

## API

Both versions expose equivalent endpoints:

| Method | Endpoint | Purpose |
|---|---|---|
| GET | `/api/employees` | List employees |
| GET | `/api/employees/{id}` | Get employee |
| POST | `/api/employees` | Create employee |
| PUT | `/api/employees/{id}` | Update employee |
| DELETE | `/api/employees/{id}` | Delete employee |

## Run the .NET 8 version

1. Install .NET 8 SDK and SQL Server (or SQL Server LocalDB).
2. Update `ConnectionStrings:DefaultConnection` in `02-Migrated-DotNet-8/EmployeeApi/appsettings.Development.json` for your machine.
3. From the migrated folder run:

```bash
dotnet restore EmployeeApi/EmployeeApi.csproj
dotnet ef database update --project EmployeeApi
dotnet run --project EmployeeApi
```

Swagger is enabled in Development. Browse the URL printed by ASP.NET Core.

## Run the .NET Framework 4.8 version

1. Use Windows and Visual Studio with .NET Framework 4.8 Developer Pack.
2. Restore NuGet packages and build `01-Legacy-DotNet-Framework/EmployeeApi.sln`.
3. Update the connection string in `Web.config` to a SQL Server instance you have.
4. Run with IIS Express. The first request creates the EF6 database using the configured initializer.

## Important

The legacy project targets **.NET Framework 4.8** (not .NET Core 4; .NET Core did not have a 4.x release). The migrated project targets **.NET 8**. This is an educational migration example, not an automated converter for arbitrary .NET 4 projects. Review package compatibility, authentication, hosting, data access, serialization, middleware and deployment for each real API.
