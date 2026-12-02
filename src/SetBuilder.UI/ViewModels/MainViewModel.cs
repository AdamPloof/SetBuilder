using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using SetBuilder.Core.Data;

namespace SetBuilder.UI.ViewModels;

public partial class MainViewModel : ViewModelBase {
    [ObservableProperty]
    public partial string Greeting { get; set; } = "Welcome to Avalonia!";

    [ObservableProperty]
    public partial ViewModelBase CurrentView { get; set; }

    private readonly RepertoireViewModel _repertoire = new(
        new SongRepository(new SetBuilderDbContext())
    );
    private readonly SetlistViewModel _setlist = new();

    public MainViewModel() {
        CurrentView = _repertoire;
    }

    [RelayCommand]
    private void ShowRepertoire() => CurrentView = _repertoire;

    [RelayCommand]
    private void ShowSetlist() => CurrentView = _setlist;
}
