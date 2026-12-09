# Legacy API — .NET Framework 4.8

This is the before-migration ASP.NET Web API 2 application.

- Target framework: .NET Framework 4.8
- Hosting: System.Web / IIS Express
- API framework: ASP.NET Web API 2
- Data access: Entity Framework 6
- Database: SQL Server LocalDB

Open `EmployeeApi.sln` in Visual Studio on Windows. Restore NuGet packages, then run with IIS Express. Change the `EmployeeContext` connection string in Web.config for another SQL Server instance.

Endpoints: GET/POST `api/employees`, GET/PUT/DELETE `api/employees/{id}`.

This sample is intentionally a classic ASP.NET application, not ASP.NET Core.
