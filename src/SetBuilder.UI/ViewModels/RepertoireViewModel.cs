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
    [NotifyCanExecuteChangedFor(nameof(EditSelectedSongCommand))]
    public partial Song? SelectedSong { get; set; }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SaveSongCommand))]
    public partial string DraftTitle { get; set; } = string.Empty;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(LoadSongsCommand))]
    [NotifyCanExecuteChangedFor(nameof(AddSongCommand))]
    [NotifyCanExecuteChangedFor(nameof(EditSelectedSongCommand))]
    [NotifyCanExecuteChangedFor(nameof(SaveSongCommand))]
    [NotifyCanExecuteChangedFor(nameof(CancelEditCommand))]
    public partial bool IsEditing { get; set; }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(LoadSongsCommand))]
    [NotifyCanExecuteChangedFor(nameof(AddSongCommand))]
    [NotifyCanExecuteChangedFor(nameof(EditSelectedSongCommand))]
    [NotifyCanExecuteChangedFor(nameof(SaveSongCommand))]
    [NotifyCanExecuteChangedFor(nameof(CancelEditCommand))]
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

    private bool CanManageSongs() => !IsBusy && !IsEditing;

    private bool CanEditSong() => CanManageSongs() && SelectedSong is not null;

    private bool CanCommitChange() => IsEditing && !IsBusy;

    private bool CanRemoveSong() => !IsBusy;

    private bool CanSaveSong() => CanCommitChange() && !string.IsNullOrWhiteSpace(DraftTitle);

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

    [RelayCommand(CanExecute = nameof(CanManageSongs))]
    private void AddSong() => BeginEdit(null);

    [RelayCommand(CanExecute = nameof(CanEditSong))]
    private void EditSelectedSong() {
        if (SelectedSong is { } song) {
            BeginEdit(song);
        }
    }

    [RelayCommand(CanExecute = nameof(CanSaveSong))]
    private async Task SaveSongAsync() {
        string submittedTitle = DraftTitle;
        if (string.IsNullOrWhiteSpace(submittedTitle)) {
            return;
        }

        IsBusy = true;
        ErrorMessage = null;

        try {
            if (SelectedSong is not null) {
                // Update Song
                SelectedSong.Title = DraftTitle;
                Song updatedSong = await _songRepo.UpdateSongAsync(SelectedSong);
                SelectedSong = updatedSong;
            } else {
                // Add new song
                Song song = await _songRepo.AddSongAsync(new Song() { Title = DraftTitle.Trim() });
                _songs.Add(song);

                if (DraftTitle == submittedTitle) {
                    // In case the user updated the title while the submission was processing,
                    // only clear the title if it was not edited while saving.
                    DraftTitle = string.Empty;
                }
            }
        } catch (Exception e) {
            ErrorMessage = $"Unable to save song. Error: {e.Message}";
        } finally {
            IsBusy = false;
        }
    }

    [RelayCommand(CanExecute = nameof(CanRemoveSong))]
    private async Task RemoveSongAsync(Song song) {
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

            if (SelectedSong?.Id == song.Id) {
                SelectedSong = null;
            }
        } catch (Exception e) {
            ErrorMessage = $"Could not remove song. Error: {e.Message}";
        } finally {
            IsBusy = false;
        }
    }


    [RelayCommand(CanExecute = nameof(CanCommitChange))]
    private void CancelEdit() {
        EndEdit();
        ErrorMessage = null;
    }

    private void BeginEdit(Song? song) {
        SelectedSong = song;
        DraftTitle = song?.Title ?? string.Empty;
        ErrorMessage = null;
        IsEditing = true;
    }

    private void EndEdit() {
        SelectedSong = null;
        DraftTitle = string.Empty;
        IsEditing = false;
    }
}
