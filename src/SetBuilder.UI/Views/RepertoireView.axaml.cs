using Avalonia.Controls;
using Avalonia.Interactivity;

using SetBuilder.UI.ViewModels;

namespace SetBuilder.UI.Views;

public partial class RepertoireView : UserControl {
    public RepertoireView() {
        InitializeComponent();
    }

    protected override void OnLoaded(RoutedEventArgs e) {
        base.OnLoaded(e);

        if (DataContext is RepertoireViewModel repertoire) {
            repertoire.LoadSongs();
        }
    }
}
