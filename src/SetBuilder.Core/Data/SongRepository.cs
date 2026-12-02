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
        return _context.Songs;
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
    public Song UpdateSong(Song song) {
        int index = _context.Songs.FindIndex(s => s.Id == song.Id);
        if (index == -1) {
            throw new ArgumentException($"Song with ID {song.Id} not found in repertoire");
        }

        _context.Songs[index] = song;

        return song;
    }

    /// <inheritdoc/>
    public bool RemoveSong(Song song) {
        int index = _context.Songs.FindIndex(s => s.Id == song.Id);
        if (index == -1) {
            return false;
        }

        _context.Songs.RemoveAt(index);

        return true;
    }
}
