namespace SetBuilder.UI.ViewModels;

/// <summary>
/// This record is used for passing setlist data between the EditSetlistView and
/// the SetlistViewModel when updating a setlist.
/// </summary>
/// <param name="SetlistId"></param>
/// <param name="Name"></param>
public record SetlistUpdateRequest(int SetlistId, string Name);
