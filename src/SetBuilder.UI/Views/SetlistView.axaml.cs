using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;

using SetBuilder.UI.ViewModels;
using SetBuilder.Core.Models;
using System;

namespace SetBuilder.UI.Views;

public partial class SetlistView : UserControl {
    public SetlistView() {
        InitializeComponent();
    }

    public async void OnEdit(object sender, RoutedEventArgs args) {
        if (sender is not Button { DataContext: Setlist setlist}) {
            return;
        }

        if (DataContext is not SetlistViewModel setlistViewModel) {
            return;
        }

        var toplevel = TopLevel.GetTopLevel(this);
        if (toplevel is not Window window) {
            throw new ArgumentException(
                $"Expected TopLevel to be of type Window. Got {nameof(window)}"
            );
        }

        var dialog = new EditSetlistWindow() {
            DataContext = new EditSetlistViewModel(setlist.Name)
        };

        string? newName = await dialog.ShowDialog<string?>(window);
        if (newName is null) {
            return;
        }

        if (setlistViewModel.UpdateSetlistCommand.CanExecute(null)) {
            SetlistUpdateRequest request = new(setlist.Id, newName);
            await setlistViewModel.UpdateSetlistCommand.ExecuteAsync(request);
        }
    }

    protected override async void OnLoaded(RoutedEventArgs args) {
        base.OnLoaded(args);

        if (DataContext is SetlistViewModel setlist) {
            await setlist.EnsureLoadedAsync();
        }
    }
}
