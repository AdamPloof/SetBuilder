using System.Collections.Generic;
using SetBuilder.Core.Models;

namespace SetBuilder.Core.Data;

public interface ISongRepository {
    /// <summary>
    /// Get all songs in the repertoire
    /// </summary>
    /// <returns></returns>
    public List<Song> ListSongs();

    /// <summary>
    /// Get a song by id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public Song? GetSong(int id);

    /// <summary>
    /// Add a new song to the repertoire
    /// </summary>
    /// <param name="song"></param>
    /// <returns></returns>
    public Song AddSong(Song song);

    /// <summary>
    /// Update an existing song
    /// </summary>
    /// <param name="song"></param>
    /// <returns></returns>
    public Task<Song> UpdateSongAsync(Song song);

    /// <summary>
    /// Delete a song. Returns true if the song was deleted successfully.
    /// </summary>
    /// <param name="song"></param>
    /// <returns></returns>
    public bool RemoveSong(Song song);
}
