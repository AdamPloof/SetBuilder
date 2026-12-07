using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

using SetBuilder.Core.Models;

namespace SetBuilder.Core.Data;

public class SetBuilderDbContext : DbContext {
    public DbSet<Song> Songs { get; set; }

    public SetBuilderDbContext(DbContextOptions<SetBuilderDbContext> options)
        : base(options) {}
}
