using Avalonia.Controls;
using Avalonia.Interactivity;
using SetBuilder.UI.ViewModels;

namespace SetBuilder.UI.Views;

public partial class SetlistView : UserControl {
    public SetlistView() {
        InitializeComponent();
    }

    protected override async void OnLoaded(RoutedEventArgs args) {
        base.OnLoaded(args);

        if (DataContext is SetlistViewModel setlist) {
            await setlist.EnsureLoadedAsync();
        }
    }
}
