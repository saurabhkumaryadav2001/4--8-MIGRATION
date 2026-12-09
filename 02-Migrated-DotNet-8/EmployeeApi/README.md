# Migrated API — ASP.NET Core 8

This is the migrated equivalent of the legacy Employee API.

- Target framework: .NET 8
- Hosting: ASP.NET Core / Kestrel
- API framework: ASP.NET Core MVC controllers
- Data access: Entity Framework Core 8
- API documentation: Swagger / OpenAPI
- Database: SQL Server

## Run

1. Install .NET 8 SDK and SQL Server.
2. Change `ConnectionStrings:DefaultConnection` in appsettings.json to your local database connection.
3. From this folder:

```bash
dotnet restore EmployeeApi/EmployeeApi.csproj
dotnet run --project EmployeeApi
```

Open Swagger at the URL printed by the application, usually `http://localhost:5080/swagger` for the included launch profile.

For an initial demo database, install EF tooling if needed, then run:

```bash
dotnet tool install --global dotnet-ef --version 8.0.11
dotnet ef migrations add InitialCreate --project EmployeeApi
dotnet ef database update --project EmployeeApi
```

The API exposes GET/POST `api/employees`, GET/PUT/DELETE `api/employees/{id}`. It uses async EF Core calls and request cancellation tokens.
