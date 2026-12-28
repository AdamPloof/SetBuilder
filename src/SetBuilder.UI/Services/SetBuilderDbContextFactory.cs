using System;
using System.IO;
using Npgsql;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

using SetBuilder.Core.Data;

namespace SetBuilder.UI.Services;

public class SetBuilderDbContextFactory : IDesignTimeDbContextFactory<SetBuilderDbContext> {
    public static DbContextOptions<SetBuilderDbContext> CreateOptions() {
        // TODO: inject configuration?
        string assemblyPath = typeof(SetBuilderDbContextFactory).Assembly.Location;
        IConfiguration configuration = new ConfigurationBuilder()
            .SetBasePath(Path.GetDirectoryName(assemblyPath)!)
            .AddJsonFile("appsettings.Development.json", optional: false)
            .Build();
        string connStr = configuration.GetConnectionString("SetBuilder")
            ?? throw new InvalidOperationException(
                "Missing ConnectionStrings:SetBuilder in appsettings.json"
            );

        var connStrBuilder = new NpgsqlConnectionStringBuilder(connStr);
        var optsBuilder = new DbContextOptionsBuilder<SetBuilderDbContext>();

#if DEBUG
        connStrBuilder.IncludeErrorDetail = true;
        optsBuilder
            .EnableDetailedErrors()
            .EnableSensitiveDataLogging();
#endif

        return optsBuilder
            .UseNpgsql(connStrBuilder.ConnectionString)
            .Options;
    }

    public SetBuilderDbContext CreateDbContext(string[] args) => new(CreateOptions());
}
