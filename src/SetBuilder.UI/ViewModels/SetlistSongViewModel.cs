using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;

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
    public partial string? ErrorMessage { get; private set; }

    public ReadOnlyObservableCollection<SetlistSong> Songs { get; }

    private readonly SetBuilderDbContext _context;
    private readonly ObservableCollection<SetlistSong> _songs = new();

    public SetlistSongViewModel(SetBuilderDbContext context) {
        _context = context;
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

    public async Task AddSongToSetlist(SetlistSong song) {
        if (Setlist is null || !CanManageSetlistSongs()) {
            return;
        }

        // TODO: check that the song doesn't already exist in the setlist

        IsBusy = true;
        ErrorMessage = null;
        try {
            await _context.SetlistSongs.AddAsync(song);
            await _context.SaveChangesAsync();
            _songs.Add(song);
        } catch (Exception e) {
            ErrorMessage = e.Message;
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

    private bool CanManageSetlistSongs() => !IsBusy;

    private bool CanLoadSetlistSongs() => !IsBusy & Setlist is not null;
}
