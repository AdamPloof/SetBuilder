using Microsoft.EntityFrameworkCore;

using SetBuilder.Core.Models;

namespace SetBuilder.Core.Data;

public class SetBuilderDbContext : DbContext {
    public DbSet<Song> Songs { get; set; }
    public DbSet<Setlist> Setlists { get; set; }
    public DbSet<SetlistSong> SetlistSongs { get; set; }

    public SetBuilderDbContext(DbContextOptions<SetBuilderDbContext> options)
        : base(options) {}
}
