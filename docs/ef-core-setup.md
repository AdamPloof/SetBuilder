# EF Core quick start for PostgreSQL

This walkthrough takes a new .NET 10 project from an empty PostgreSQL database to saving and reading a setlist with EF Core 10. You need the .NET 10 SDK, a running local PostgreSQL server, and the `psql` client.

Run shell commands from the solution root. The examples use SetBuilder’s two-project layout. Substitute your own project paths and namespaces.

- `src/SetBuilder.Core` holds the entities, database context, and generated migrations.
- `src/SetBuilder.UI` is the executable. It references Core and serves as the EF CLI startup project.

For a single-project app, run the commands in the directory containing its `.csproj`, install both packages there, and omit the project paths and migration project flags below.

## 1. Create a local database

Connect as a PostgreSQL administrator. Substitute your local administrator’s role name if it differs from `postgres`.

```sh
psql -h localhost -U postgres -d postgres
```

At the `psql` prompt, create a login role and make it the owner of the development database so it can create tables. The password below is for this local example.

```sql
CREATE ROLE setbuilder_app LOGIN PASSWORD 'local-dev-only';
CREATE DATABASE setbuilder_dev OWNER setbuilder_app;
```

Enter `\q` to return to the shell. If you already have a development database, use its connection details in step 3 and ensure the role can create tables in the target schema. [PostgreSQL psql reference](https://www.postgresql.org/docs/current/app-psql.html)

## 2. Install the provider and migration tools

Install Npgsql in the project that defines the context. Install the EF Core design package in the startup project so the CLI can load the app and create migrations.

```sh
dotnet add src/SetBuilder.Core package Npgsql.EntityFrameworkCore.PostgreSQL --version '10.*'
dotnet add src/SetBuilder.UI package Microsoft.EntityFrameworkCore.Design --version '10.*'
dotnet tool install --global dotnet-ef --version '10.*'
dotnet ef --version
```

If the global tool is already installed, skip the install command. If its major version differs from 10, use `dotnet tool update --global dotnet-ef --version '10.*' --allow-downgrade`. [Npgsql EF Core provider](https://www.npgsql.org/efcore/) · [EF Core CLI reference](https://learn.microsoft.com/en-us/ef/core/cli/dotnet)

## 3. Define the entity and database context

Create `Models/Setlist.cs` in Core. EF Core recognizes `Id` as the primary key by convention.

```csharp
namespace SetBuilder.Core.Models;

public class Setlist
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}
```

Create `Data/SetBuilderDbContext.cs` in Core. The `Setlists` property exposes the table for queries and writes. Both the app and the migration tools can construct this context and connect using the same local settings.

```csharp
using Microsoft.EntityFrameworkCore;
using SetBuilder.Core.Models;

namespace SetBuilder.Core.Data;

public class SetBuilderDbContext : DbContext
{
    public DbSet<Setlist> Setlists => Set<Setlist>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseNpgsql(
            "Host=localhost;Port=5432;Database=setbuilder_dev;Username=setbuilder_app;Password=local-dev-only");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Setlist>()
            .Property(setlist => setlist.Name)
            .IsRequired()
            .HasMaxLength(200);
    }
}
```

## 4. Create and apply the first migration

Generate `InitialCreate` from the model. Open the generated migration in Core’s `Migrations/` directory and check that its `Up` method creates `Setlists` with the expected columns.

```sh
dotnet ef migrations add InitialCreate --project src/SetBuilder.Core --startup-project src/SetBuilder.UI
```

Apply the migration, then list migrations to confirm that `InitialCreate` is no longer marked pending.

```sh
dotnet ef database update --project src/SetBuilder.Core --startup-project src/SetBuilder.UI
dotnet ef migrations list --project src/SetBuilder.Core --startup-project src/SetBuilder.UI
```

Commit the generated migration and model snapshot. After each schema change, repeat these commands with a descriptive new migration name in place of `InitialCreate`.

## 5. Save and read a row

In an async application command or service method, import `Microsoft.EntityFrameworkCore`, `SetBuilder.Core.Data`, and `SetBuilder.Core.Models`, then run the following code.

```csharp
await using var db = new SetBuilderDbContext();

var setlist = new Setlist { Name = "Friday rehearsal" };
db.Setlists.Add(setlist);
await db.SaveChangesAsync();

var saved = await db.Setlists
    .AsNoTracking()
    .SingleAsync(row => row.Id == setlist.Id);
```

After the query, `saved.Name` should be `"Friday rehearsal"` and `saved.Id` should contain the database-generated key. Each run inserts a new row. Give each independent command its own context and await each operation before reusing that context. [DbContext lifetime and configuration](https://learn.microsoft.com/en-us/ef/core/dbcontext-configuration/)

## Before deploying

- **Credentials.** Replace the hardcoded development string with configuration supplied by the deployment environment or a secret store. Keep real passwords out of source control and distributed desktop binaries. [EF Core connection strings](https://learn.microsoft.com/en-us/ef/core/miscellaneous/connection-strings)
- **Permissions.** Use a deployment role for schema changes. Grant the runtime role only the data access the application needs. [Applying migrations](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/applying)
- **Schema updates.** Review and test migrations against a staging database. Deploy a reviewed SQL script or migration bundle through your release process. [Migration scripts and bundles](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/applying)

## 6. Appendix

### Load the connection string from appsettings.json

To configure the database in the startup project, move the local connection string into `src/SetBuilder.UI/appsettings.json`. The key `SetBuilder` is the name the app will look up.

```json
{
  "ConnectionStrings": {
    "SetBuilder": "Host=localhost;Port=5432;Database=setbuilder_dev;Username=setbuilder_app;Password=local-dev-only"
  }
}
```

Install the JSON configuration provider in the startup project.

```sh
dotnet add src/SetBuilder.UI package Microsoft.Extensions.Configuration.Json --version '10.*'
```

Add this item group inside `SetBuilder.UI.csproj` so the build copies the file beside the application assembly. Use only local development credentials in this file. [.NET JSON configuration provider](https://learn.microsoft.com/en-us/dotnet/core/extensions/configuration-providers#json-configuration-provider)

```xml
<ItemGroup>
    <None Update="appsettings.json" CopyToOutputDirectory="PreserveNewest" />
</ItemGroup>
```

In Core, replace the context’s `OnConfiguring` method with this constructor. Keep the `Setlists` property and `OnModelCreating` method from the example above.

```csharp
public SetBuilderDbContext(DbContextOptions<SetBuilderDbContext> options)
    : base(options)
{
}
```

In the startup project, create `SetBuilderDbContextFactory.cs`. The app can call `CreateOptions()` at startup. The EF CLI discovers the factory and calls `CreateDbContext` when you run the migration commands in step 4. Both read the file beside the UI assembly, so the shell’s working directory can vary. [EF Core design-time context creation](https://learn.microsoft.com/en-us/ef/core/cli/dbcontext-creation#from-a-design-time-factory)

```csharp
using System;
using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using SetBuilder.Core.Data;

namespace SetBuilder.UI;

public class SetBuilderDbContextFactory : IDesignTimeDbContextFactory<SetBuilderDbContext>
{
    public static DbContextOptions<SetBuilderDbContext> CreateOptions()
    {
        var assemblyPath = typeof(SetBuilderDbContextFactory).Assembly.Location;
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Path.GetDirectoryName(assemblyPath)!)
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        var connectionString = configuration.GetConnectionString("SetBuilder")
            ?? throw new InvalidOperationException("Missing ConnectionStrings:SetBuilder in appsettings.json.");

        return new DbContextOptionsBuilder<SetBuilderDbContext>()
            .UseNpgsql(connectionString)
            .Options;
    }

    public SetBuilderDbContext CreateDbContext(string[] args) => new(CreateOptions());
}
```

In `App.axaml.cs`, build the options once with `var dbOptions = SetBuilderDbContextFactory.CreateOptions();` and pass them to the view model or service that runs database commands. In step 5, use those options when constructing the context.

```csharp
await using var db = new SetBuilderDbContext(dbOptions);
```

### Create a DbContext in application code

Choose the approach that gives each database operation a clear beginning and end. For example, a “save setlist” command can load the setlist, edit it, and save changes with one context. Two commands that can run concurrently need separate contexts. [EF Core context lifetime](https://learn.microsoft.com/en-us/ef/core/dbcontext-configuration/#the-dbcontext-lifetime)

| When to use it | How to get the context | Who disposes it |
| --- | --- | --- |
| A small app creates its own view models and services | Construct `new SetBuilderDbContext(dbOptions)` inside the command, using the options built at startup. | The command, with `await using`. |
| A desktop app uses dependency injection (DI) and its view models live across many commands | Inject `IDbContextFactory<SetBuilderDbContext>` and create a context each time a command runs. | The command, with `await using`. |
| Several services need to share tracked changes during one operation | Register `AddDbContext<SetBuilderDbContext>` and inject the context into services resolved from the same DI scope. | The container, when the scope ends. |

#### Inject a factory into a desktop service

Use the public options constructor from the JSON example. In the UI startup project, import `Microsoft.Extensions.DependencyInjection`, `Microsoft.EntityFrameworkCore`, and `SetBuilder.Core.Data`. At app startup, register the options from the preceding subsection, EF Core’s runtime factory, and the service that needs database access.

```csharp
var services = new ServiceCollection();
services.AddSingleton(SetBuilderDbContextFactory.CreateOptions());
services.AddDbContextFactory<SetBuilderDbContext>();
services.AddTransient<SetlistService>();

var provider = services.BuildServiceProvider();
var setlistService = provider.GetRequiredService<SetlistService>();
```

Pass `setlistService` to the view model that runs the command. Keep the provider alive for the app’s lifetime and dispose it at shutdown. If the app already has a DI host, add the registrations to its service collection and let the host manage the provider.

```csharp
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SetBuilder.Core.Data;
using SetBuilder.Core.Models;

namespace SetBuilder.UI;

public class SetlistService(IDbContextFactory<SetBuilderDbContext> factory)
{
    public async Task<int> AddAsync(string name)
    {
        await using var db = await factory.CreateDbContextAsync();

        var setlist = new Setlist { Name = name };
        db.Setlists.Add(setlist);
        await db.SaveChangesAsync();
        return setlist.Id;
    }
}
```

Here, the DI container supplies the service’s constructor argument. Each call to `AddAsync` gets a fresh context with the shared PostgreSQL options. The design-time factory in the preceding subsection still supplies the context for migrations. [EF Core runtime factories](https://learn.microsoft.com/en-us/ef/core/dbcontext-configuration/#use-a-dbcontext-factory)

#### Inject a scoped context when services share one operation

Use `services.AddDbContext<SetBuilderDbContext>(options => options.UseNpgsql(connectionString))` with the connection string read from configuration. Register the collaborating services with `AddScoped` and have each accept `SetBuilderDbContext` in its constructor. ASP.NET Core supplies a scope per request. In a desktop app, inject `IServiceScopeFactory` into the command handler, open a scope with `await using var scope = scopeFactory.CreateAsyncScope();`, and resolve the operation’s service from `scope.ServiceProvider`. The services share one context until the command exits and the scope disposes it. [EF Core and dependency injection](https://learn.microsoft.com/en-us/ef/core/dbcontext-configuration/#dbcontext-in-dependency-injection-for-aspnet-core)
