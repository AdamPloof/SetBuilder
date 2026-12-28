using System;
using System.Linq;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using SetBuilder.Core.Models;
using SetBuilder.Core.Data;

namespace SetBuilder.UI.ViewModels;

public partial class RepertoireViewModel : ViewModelBase {
    // TODO: just use the DbContext
    private readonly ISongRepository _songRepo;
    private readonly ObservableCollection<Song> _songs = new();
    private bool _isLoaded = false;

    public string Title => "Repertoire";

    public ReadOnlyObservableCollection<Song> Songs { get; }

    [ObservableProperty]
    public partial Song? SelectedSong { get; set; }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(EditSongCommand))]
    [NotifyCanExecuteChangedFor(nameof(UpdateSongCommand))]
    [NotifyPropertyChangedFor(nameof(ActiveSongId))]
    public partial Song? ActiveSong { get; set; }

    public int? ActiveSongId => ActiveSong?.Id;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(UpdateSongCommand))]
    public partial string UpdatedSongTitle { get; set; } = string.Empty;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(AddSongCommand))]
    public partial string NewSongTitle { get; set; } = string.Empty;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(LoadSongsCommand))]
    [NotifyCanExecuteChangedFor(nameof(AddSongCommand))]
    [NotifyCanExecuteChangedFor(nameof(EditSongCommand))]
    [NotifyCanExecuteChangedFor(nameof(UpdateSongCommand))]
    [NotifyCanExecuteChangedFor(nameof(CancelEditCommand))]
    public partial bool IsEditing { get; private set; }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(LoadSongsCommand))]
    [NotifyCanExecuteChangedFor(nameof(AddSongCommand))]
    [NotifyCanExecuteChangedFor(nameof(EditSongCommand))]
    [NotifyCanExecuteChangedFor(nameof(UpdateSongCommand))]
    [NotifyCanExecuteChangedFor(nameof(CancelEditCommand))]
    public partial bool IsBusy { get; private set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ShowError))]
    public partial string? ErrorMessage { get; private set; }

    public bool ShowError => !string.IsNullOrWhiteSpace(ErrorMessage);

    public RepertoireViewModel(ISongRepository songRepo) {
        _songRepo = songRepo;
        Songs = new ReadOnlyObservableCollection<Song>(_songs);
    }

    public async Task EnsureLoadedAsync() {
        if (!_isLoaded && LoadSongsCommand.CanExecute(null)) {
            await LoadSongsCommand.ExecuteAsync(null);
        }
    }

    private bool CanManageSongs() => !IsBusy && !IsEditing;

    private bool CanEditSong() => CanManageSongs();

    private bool CanCancelEdit() => IsEditing && !IsBusy;

    private bool CanRemoveSong() => !IsBusy;

    private bool CanUpdateSong() => CanCancelEdit() && !string.IsNullOrWhiteSpace(UpdatedSongTitle);

    private bool CanAddSong() => CanManageSongs() && !string.IsNullOrWhiteSpace(NewSongTitle);

    [RelayCommand(CanExecute = nameof(CanManageSongs))]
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
            // Add new song
            Song song = await _songRepo.AddSongAsync(new Song() { Title = NewSongTitle.Trim() });
            _songs.Add(song);
            if (NewSongTitle == submittedTitle) {
                // Only clear the title if it was not edited while saving.
                NewSongTitle = string.Empty;
            }
        } catch (Exception e) {
            ErrorMessage = $"Unable to save new song. Error: {e.Message}";
        } finally {
            IsBusy = false;
        }
    }

    [RelayCommand(CanExecute = nameof(CanEditSong))]
    private void EditSong() {
        if (ActiveSong is null) {
            return;
        }

        BeginEdit(ActiveSong);
    }

    [RelayCommand(CanExecute = nameof(CanUpdateSong))]
    private async Task UpdateSongAsync() {
        string submittedTitle = UpdatedSongTitle;
        if (string.IsNullOrWhiteSpace(submittedTitle)) {
            return;
        }

        if (ActiveSong is null) {
            // Should never happen.
            throw new InvalidOperationException("ActiveSong is empty.");
        }

        IsBusy = true;
        ErrorMessage = null;
        try {
            ActiveSong.Title = UpdatedSongTitle;
            Song updatedSong = await _songRepo.UpdateSongAsync(ActiveSong);
            int idx = _songs.IndexOf(ActiveSong);
            if (idx > -1) {
                _songs[idx] = updatedSong;
            }
        } catch (Exception e) {
            ErrorMessage = $"Unable to save song. Error: {e.Message}";
        } finally {
            ActiveSong = null;
            IsBusy = false;
            IsEditing = false;
        }
    }

    [RelayCommand(CanExecute = nameof(CanRemoveSong))]
    private async Task RemoveSongAsync(int songId) {
        Song? song = _songs.FirstOrDefault(s => s.Id == songId);
        if (song is null) {
            return;
        }

        IsBusy = true;
        ErrorMessage = null;
        try {
            if (!await _songRepo.RemoveSongAsync(song)) {
                ErrorMessage = "Unable to remove song";
                return;
            }

            for (int i = 0; i < _songs.Count; i++) {
                if (_songs[i].Id == song.Id) {
                    _songs.RemoveAt(i);
                }
            }

            if (ActiveSong?.Id == song.Id) {
                ActiveSong = null;
            }
        } catch (Exception e) {
            ErrorMessage = $"Could not remove song. Error: {e.Message}";
        } finally {
            IsBusy = false;
        }
    }

    [RelayCommand(CanExecute = nameof(CanCancelEdit))]
    private void CancelEdit() {
        EndEdit();
        ErrorMessage = null;
    }

    private void BeginEdit(Song? song) {
        ActiveSong = song;
        UpdatedSongTitle = song?.Title ?? string.Empty;
        ErrorMessage = null;
        IsEditing = true;
    }

    private void EndEdit() {
        ActiveSong = null;
        UpdatedSongTitle = string.Empty;
        IsEditing = false;
    }
}
