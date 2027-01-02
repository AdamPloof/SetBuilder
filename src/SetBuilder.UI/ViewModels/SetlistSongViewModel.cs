using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.Extensions.Logging;

using SetBuilder.Core.Data;
using SetBuilder.Core.Models;

namespace SetBuilder.UI.ViewModels;

public partial class SetlistSongViewModel : ViewModelBase {
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(LoadSetlistSongsCommand))]
    public partial Setlist? Setlist { get; private set; } = null;

    [ObservableProperty]
    public partial bool IsBusy { get; private set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ShowError))]
    public partial string? ErrorMessage { get; private set; }

    public bool ShowError => !string.IsNullOrWhiteSpace(ErrorMessage);

    public ReadOnlyObservableCollection<SetlistSong> Songs { get; }

    private readonly SetBuilderDbContext _context;
    private readonly ObservableCollection<SetlistSong> _songs = new();

    private readonly ILogger _logger;

    public SetlistSongViewModel(
        SetBuilderDbContext context,
        ILogger<SetlistSongViewModel> logger
    ) {
        _context = context;
        _logger = logger;
        Songs = new ReadOnlyObservableCollection<SetlistSong>(_songs);
    }

    public async Task SetSetlistAsync(Setlist? setlist) {
        if (setlist is null) {
            Setlist = setlist;
            _songs.Clear();

            return;
        }

        bool shouldLoad = false;
        if (setlist.Id != Setlist?.Id) {
            // Only load songs if the selected setlist changed.
            shouldLoad = true;
        }

        Setlist = setlist;
        if (shouldLoad) {
            await LoadSetlistSongsAsync();
        }
    }

    public async Task AddSongToSetlist(Song song, Setlist setlist) {
        _logger.LogDebug($"Adding song: {song.Id}, setlist: {setlist.Id}");
        if (!CanManageSetlistSongs()) {
            return;
        }

        SetlistSong? existing = _songs.FirstOrDefault(
            s => s.SongId == song.Id && s.SetlistId == setlist.Id
        );
        if (existing is not null) {
            // Song already exists in Setlist, abort
            _logger.LogDebug($"song: {song.Id} already exists in setlist: {setlist.Id}");
            return;
        }

        // Add song to the end of the setlist
        int order = await _context.SetlistSongs.CountAsync();
        SetlistSong setlistSong = new() {
            SongId = song.Id,
            SetlistId = setlist.Id,
            Order = order
        };

        IsBusy = true;
        ErrorMessage = null;
        try {
            await _context.SetlistSongs.AddAsync(setlistSong);
            await _context.SaveChangesAsync();

            setlistSong.Song = song;
            setlistSong.Setlist = setlist;
            _songs.Add(setlistSong);
        } catch (Exception e) {
            ErrorMessage = e.Message;
            _logger.LogError(e, e.Message);
        } finally {
            IsBusy = false;
        }
    }

    [RelayCommand(CanExecute = nameof(CanLoadSetlistSongs))]
    private async Task LoadSetlistSongsAsync() {
        if (Setlist is null) {
            return;
        }

        IsBusy = true;
        ErrorMessage = null;
        try {
            List<SetlistSong> songs = await _context.SetlistSongs
                .Where(s => s.SetlistId == Setlist.Id)
                .Include(s => s.Song)
                .ToListAsync();
            _songs.Clear();
            songs.ForEach(_songs.Add);
        } catch (Exception e) {
            ErrorMessage = $"Unable to load Setlist songs. Error: {e.Message}";
        } finally {
            IsBusy = false;
        }
    }

    [RelayCommand(CanExecute = nameof(CanManageSetlistSongs))]
    private async Task UpdateNote(SetlistSongUpdateRequest request) {
        IsBusy = true;
        ErrorMessage = null;
        SetlistSong? song = null;

        try {
            song = await _context.SetlistSongs.FindAsync(request.SetlistSongId);
            if (song is null) {
                throw new ArgumentException(
                    $"Could not find setlist song for ID {request.SetlistSongId}"
                );
            }

            song.Note = request.Note;
            await _context.SaveChangesAsync();
        } catch (Exception e) {
            if (song is not null) {
                PropertyEntry<SetlistSong, string?> note = _context.Entry(song).Property(s => s.Note);
                song.Note = note.OriginalValue;
                note.IsModified = false;
            }

            ErrorMessage = e.Message;
            _logger.LogError($"Unable to update note for setlist song {song?.Id}");
        } finally {
            IsBusy = false;
        }
    }

    [RelayCommand(CanExecute = nameof(CanManageSetlistSongs))]
    private async Task RemoveSong(int setlistSongId) {
        SetlistSong? setlistSong = await _context.SetlistSongs.FindAsync(setlistSongId);
        if (setlistSong is null) {
            return;
        }

        IsBusy = true;
        ErrorMessage = null;
        try {
            _context.SetlistSongs.Remove(setlistSong);
            await _context.SaveChangesAsync();
            for (int i = 0; i < _songs.Count; i++) {
                if (_songs[i].Id == setlistSongId) {
                    _songs.RemoveAt(i);
                }
            }
        } catch (Exception e) {
            ErrorMessage = e.Message;
        } finally {
            IsBusy = false;
        }
    }

    private bool CanManageSetlistSongs() => !IsBusy;

    private bool CanLoadSetlistSongs() => !IsBusy & Setlist is not null;
}
