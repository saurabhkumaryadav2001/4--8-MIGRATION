# .NET Framework 4.8 → .NET 8 API Migration Lab

Compare the same Employee CRUD API built in two different runtimes.

## Project layout
- `01-Legacy-DotNet-Framework/` — ASP.NET Web API 2, .NET Framework 4.8, EF6, System.Web and IIS Express.
- `02-Migrated-DotNet-8/` — ASP.NET Core 8 Web API, EF Core 8, built-in DI, Kestrel and Swagger.
- `docs/MIGRATION-GUIDE.md` — migration differences and practical checklist.

## API routes
Both versions expose GET/POST `/api/employees`, GET/PUT/DELETE `/api/employees/{id}`.

## Run migrated .NET 8
Install .NET 8 SDK and SQL Server. Update the connection string in `02-Migrated-DotNet-8/EmployeeApi/appsettings.json`. Then:
```bash
cd 02-Migrated-DotNet-8
dotnet restore EmployeeApi/EmployeeApi.csproj
dotnet tool install --global dotnet-ef --version 8.0.11
dotnet ef migrations add InitialCreate --project EmployeeApi
dotnet ef database update --project EmployeeApi
dotnet run --project EmployeeApi
```
Use the Swagger URL shown at startup (included launch profile: http://localhost:5080/swagger).

## Run legacy .NET Framework 4.8
On Windows, install Visual Studio with ASP.NET workload and .NET Framework 4.8 Developer Pack. Restore NuGet packages, open `01-Legacy-DotNet-Framework/EmployeeApi.sln`, update `Web.config` connection string if needed, and run with IIS Express.

## Note about versions
The legacy side is **.NET Framework 4.8**, not “.NET Core 4”. .NET Core did not have a 4.x release. The migrated side is .NET 8. This demonstrates a deliberate port, not a one-line TargetFramework edit. See the migration guide before applying the same steps to a real production API.
