# .NET Framework 4.8 → .NET 8 migration guide

This lab migrates one Employee CRUD API. It demonstrates the shape of a migration; a real enterprise API needs an inventory of packages, authentication, hosting integrations, background jobs, serialization contracts, database behavior and deployment before code conversion begins.

## Main differences

| Concern | Legacy side | Migrated side |
|---|---|---|
| Target | .NET Framework 4.8 | .NET 8 |
| Web framework | ASP.NET Web API 2 | ASP.NET Core MVC |
| Entry point | Global.asax / Application_Start | Program.cs / minimal hosting |
| Hosting | System.Web, IIS | Kestrel, ASP.NET Core hosting |
| Routing | WebApiConfig / HttpConfiguration | Attribute routing / endpoint routing |
| Controller result | IHttpActionResult | IActionResult / ActionResult<T> |
| Dependency injection | Often external container or manual setup | Built-in IServiceCollection |
| Data access | Entity Framework 6 | Entity Framework Core 8 |
| Configuration | Web.config | appsettings.json + environment variables |
| JSON | Newtonsoft.Json commonly default | System.Text.Json by default (Newtonsoft package available if needed) |
| Async | Often synchronous EF6 in older code | Async EF Core with CancellationToken |
| API docs | Additional Swagger package/setup | OpenAPI/Swagger via Swashbuckle |

## Migration steps for a real API

1. **Inventory:** record target framework, project type, NuGet packages, APIs, IIS settings, Windows-only dependencies, scheduled jobs and integrations.
2. **Create a new host:** create an ASP.NET Core 8 Web API project. Do not expect a .NET Framework project file to become compatible just by changing TargetFramework.
3. **Move configuration:** translate appSettings/connectionStrings and transforms from Web.config into appsettings files and environment variables. Move secrets to a secret store.
4. **Port routing and controllers:** replace HttpConfiguration/WebApiConfig and IHttpActionResult with ASP.NET Core middleware, attribute routing and IActionResult.
5. **Replace System.Web:** HttpContext.Current, HttpModules, HttpHandlers and System.Web dependencies require redesign using middleware, IHttpContextAccessor, hosted services or supported alternatives.
6. **Rebuild DI:** register services in IServiceCollection and use constructor injection. Confirm service lifetimes (Singleton/Scoped/Transient).
7. **Migrate data access:** assess EF6 compatibility and provider behavior, then port to EF Core; review LINQ translation, lazy loading, transactions, migrations and SQL behavior.
8. **Review serialization:** preserve casing, date/time formats, null behavior, enum values and error contracts. Add compatibility settings/tests before switching serializers.
9. **Port authentication:** migrate Forms Authentication, OWIN, cookies, Windows auth or custom JWT logic deliberately. Test claims, roles, token validation and authorization policies.
10. **Test and deploy:** add unit/integration/contract tests, compare response payloads and status codes, configure reverse proxy/TLS/forwarded headers, logging, health checks and production observability.

## Important cautions

- .NET Framework 4.8 and .NET 8 are different runtimes; there is no safe one-line framework version upgrade.
- ASP.NET Core does not include System.Web.
- EF Core is not a drop-in replacement for EF6. Validate query behavior and migrations.
- A package being available on NuGet does not guarantee that it supports .NET 8 or behaves identically.
- Treat this repository as a teaching baseline, not a universal migration script.
