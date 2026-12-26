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

    protected override async void OnLoaded(RoutedEventArgs args) {
        base.OnLoaded(args);

        if (DataContext is SetlistSongViewModel setlistSongs) {
            // Load songs if setlist is selected
        }
    }
}
