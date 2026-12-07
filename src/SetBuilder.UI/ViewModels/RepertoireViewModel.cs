using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using SetBuilder.Core.Models;
using SetBuilder.Core.Data;

namespace SetBuilder.UI.ViewModels;

public partial class RepertoireViewModel : ViewModelBase {
    private readonly ISongRepository _songRepo;
    private readonly ObservableCollection<Song> _songs = new();
    private bool _isLoaded = false;

    public string Title => "Repertoire";

    public ReadOnlyObservableCollection<Song> Songs { get; }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(AddSongCommand))]
    public partial string NewSongTitle { get; set; } = string.Empty;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(LoadSongsCommand))]
    [NotifyCanExecuteChangedFor(nameof(AddSongCommand))]
    public partial bool IsBusy { get; private set; }

    [ObservableProperty]
    public partial string? ErrorMessage { get; private set; }

    public RepertoireViewModel(ISongRepository songRepo) {
        _songRepo = songRepo;
        Songs = new ReadOnlyObservableCollection<Song>(_songs);
    }

    public async Task EnsureLoadedAsync() {
        if (!_isLoaded && LoadSongsCommand.CanExecute(null)) {
            await LoadSongsCommand.ExecuteAsync(null);
        }
    }

    private bool CanLoadSongs() => !IsBusy;

    private bool CanAddSong() => !IsBusy && !string.IsNullOrWhiteSpace(NewSongTitle);

    [RelayCommand(CanExecute = nameof(CanLoadSongs))]
    private async Task LoadSongsAsync() {
        IsBusy = true;
        ErrorMessage = null;

        try {
            List<Song> songs = await _songRepo.ListSongsAsync();

            _songs.Clear();
            foreach (Song song in songs) {
                _songs.Add(song);
            }

            _isLoaded = true;
        } catch (Exception e) {
            ErrorMessage = $"Could not load repertoire. Error: {e.Message}";
        } finally {
            IsBusy = false;
        }
    }

    [RelayCommand(CanExecute = nameof(CanAddSong))]
    private async Task AddSongAsync() {
        string submittedTitle = NewSongTitle;
        if (string.IsNullOrWhiteSpace(submittedTitle)) {
            return;
        }

        IsBusy = true;
        ErrorMessage = null;

        try {
            Song song = await _songRepo.AddSongAsync(new Song() { Title = NewSongTitle.Trim() });
            _songs.Add(song);

            if (NewSongTitle == submittedTitle) {
                // In case the user updated the title while the submission was processing,
                // only clear the title if it was not edited while saving.
                NewSongTitle = string.Empty;
            }
        } catch (Exception e) {
            ErrorMessage = $"Unable to add song. Error: {e.Message}";
        } finally {
            IsBusy = false;
        }
    }
}
