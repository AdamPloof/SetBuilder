namespace SetBuilder.UI.ViewModels;

/// <summary>
/// This record is used for passing setlist song data between the EditSetlistSongView and
/// the SetlistSongViewModel when updating a setlist song.
/// </summary>
/// <param name="SetlistSongId"></param>
/// <param name="Note"></param>
public record SetlistSongUpdateRequest(int SetlistSongId, string? Note);
