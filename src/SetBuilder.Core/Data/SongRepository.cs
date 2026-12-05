using System.Collections.Generic;

using SetBuilder.Core.Models;

namespace SetBuilder.Core.Data;

public class SongRepository : ISongRepository {
    private SetBuilderDbContext _context;

    public SongRepository(SetBuilderDbContext context) {
        _context = context;
    }

    /// <inheritdoc/>
    public List<Song> ListSongs() {
        return _context.Songs.ToList();
    }

    /// <inheritdoc/>
    public Song? GetSong(int id) {
        return _context.Songs.FirstOrDefault(s => s.Id == id);
    }

    /// <inheritdoc/>
    public Song AddSong(Song song) {
        _context.Songs.Add(song);

        return song;
    }

    /// <inheritdoc/>
    public async Task<Song> UpdateSongAsync(Song song) {
        _context.Songs.FirstOrDefault(s => s.Id == song.Id)?.Title = song.Title;
        await _context.SaveChangesAsync();

        return song;
    }

    /// <inheritdoc/>
    public bool RemoveSong(Song song) {
        // TODO: implement me
        return true;
    }
}
