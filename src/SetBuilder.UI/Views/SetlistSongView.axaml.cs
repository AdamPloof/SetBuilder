using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;

using SetBuilder.UI.ViewModels;
using SetBuilder.Core.Models;
using System;

namespace SetBuilder.UI.Views;

public partial class SetlistSongView : UserControl {
    public SetlistSongView() {
        InitializeComponent();
    }

    public async void OnEdit(object sender, RoutedEventArgs args) {
        if (sender is not Button { DataContext: SetlistSong setlistSong}) {
            return;
        }

        if (DataContext is not SetlistSongViewModel setlistSongViewModel) {
            return;
        }

        var toplevel = TopLevel.GetTopLevel(this);
        if (toplevel is not Window window) {
            throw new ArgumentException(
                $"Expected TopLevel to be of type Window. Got {nameof(window)}"
            );
        }

        var dialog = new EditSetlistSongWindow() {
            DataContext = new EditSetlistSongViewModel(
                setlistSong.Song.Title,
                setlistSong.Note ?? string.Empty
            )
        };

        string? newNote = await dialog.ShowDialog<string?>(window);
        if (newNote is null) {
            return;
        }

        if (string.Empty == newNote) {
            newNote = null;
        }

        if (setlistSongViewModel.UpdateNoteCommand.CanExecute(null)) {
            SetlistSongUpdateRequest request = new(setlistSong.Id, newNote);
            await setlistSongViewModel.UpdateNoteCommand.ExecuteAsync(request);
        }
    }

    protected override async void OnLoaded(RoutedEventArgs args) {
        base.OnLoaded(args);

        if (DataContext is SetlistSongViewModel setlistSongs) {
            // Load songs if setlist is selected
        }
    }
}
