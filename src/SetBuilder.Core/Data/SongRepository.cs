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

        return await context.Songs
            .AsNoTracking()
            .ToListAsync();
    }

    /// <inheritdoc/>
    public async Task<Song?> GetSongAsync(int id) {
        SetBuilderDbContext context = await _factory.CreateDbContextAsync();

        return await context.Songs
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id);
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

        Song? existing = await context.Songs.FindAsync(song.Id);
        if (existing is null) {
            throw new ArgumentException($"Could not update song. No song found for ID: {song.Id}");
        }

        existing.Title = song.Title;
        await context.SaveChangesAsync();

        return song;
    }

    /// <inheritdoc/>
    public async Task<bool> RemoveSongAsync(Song song) {
        SetBuilderDbContext context = await _factory.CreateDbContextAsync();

        Song? existing = await context.Songs.FindAsync(song.Id);
        if (existing is null) {
            throw new ArgumentException($"Could not delete song. No song found for ID: {song.Id}");
        }

        context.Songs.Remove(existing);
        await context.SaveChangesAsync();

        return true;
    }
}
