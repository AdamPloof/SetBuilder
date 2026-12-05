using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

using SetBuilder.Core.Models;

namespace SetBuilder.Core.Data;

public class SetBuilderDbContext : DbContext {
    public DbSet<Song> Songs { get; set; }

    public string ConnectionString { get; }

    public SetBuilderDbContext() {
        ConnectionString = "Host=localhost;Port=5432;Database=setbuilder;Username=setbuilder_app;Password=test";
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) {
        optionsBuilder.UseNpgsql(ConnectionString);
    }
}
