using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

using SetBuilder.Core.Models;

namespace SetBuilder.Core.Data;

public class SongRepository : ISongRepository {
    private IDbContextFactory<SetBuilderDbContext> _factory;

    public SongRepository(IDbContextFactory<SetBuilderDbContext> factory) {
        _factory = factory;
    }

    /// <inheritdoc/>
    public async Task<List<Song>> ListSongsAsync() {
        SetBuilderDbContext context = await _factory.CreateDbContextAsync();

        return await context.Songs.ToListAsync();
    }

    /// <inheritdoc/>
    public async Task<Song?> GetSongAsync(int id) {
        SetBuilderDbContext context = await _factory.CreateDbContextAsync();

        return await context.Songs.FindAsync(id);
    }

    /// <inheritdoc/>
    public async Task<Song> AddSongAsync(Song song) {
        SetBuilderDbContext context = await _factory.CreateDbContextAsync();

        await context.Songs.AddAsync(song);
        await context.SaveChangesAsync();

        return song;
    }

    /// <inheritdoc/>
    public async Task<Song> UpdateSongAsync(Song song) {
        SetBuilderDbContext context = await _factory.CreateDbContextAsync();
        // TODO: pretty sure there's a better way to update.
        Song? existing = await context.Songs.FindAsync(song.Id);
        existing?.Title = song.Title;

        await context.SaveChangesAsync();

        return song;
    }

    /// <inheritdoc/>
    public bool RemoveSong(Song song) {
        // TODO: implement me
        return true;
    }
}
