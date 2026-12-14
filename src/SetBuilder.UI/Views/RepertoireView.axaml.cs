using System.Threading.Tasks;
using System.Collections.Generic;

using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Data.Converters;
using Avalonia.Input;

using SetBuilder.Core.Models;
using SetBuilder.UI.ViewModels;

namespace SetBuilder.UI.Views;

public partial class RepertoireView : UserControl {
    public static FuncMultiValueConverter<int?, bool> IsActiveSong { get; } =
        new((IReadOnlyList<int?> ids) =>
            ids is [int rowId, int activeId] && rowId == activeId);

    public RepertoireView() {
        InitializeComponent();
    }

    protected override async void OnLoaded(RoutedEventArgs args) {
        base.OnLoaded(args);

        if (DataContext is RepertoireViewModel repertoire) {
            await repertoire.EnsureLoadedAsync();
        }
    }

    private void OnSongDoubleTapped(object? sender, TappedEventArgs e) {
        if (
            sender is not Control { DataContext: Song song }
            || DataContext is not RepertoireViewModel vm
            || vm.IsEditing || vm.IsBusy
        ) {
            return;
        }

        vm.ActiveSong = song;
        if (vm.EditSongCommand.CanExecute(null)) {
            vm.EditSongCommand.Execute(null);
            e.Handled = true;
        }
    }
}
