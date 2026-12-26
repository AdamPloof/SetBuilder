using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using SetBuilder.Core.Data;

namespace SetBuilder.UI.ViewModels;

public partial class MainViewModel : ViewModelBase {
    [ObservableProperty]
    public partial string Greeting { get; set; } = "Welcome to Avalonia!";

    [ObservableProperty]
    public partial ViewModelBase CurrentView { get; set; }

    public SetlistViewModel Setlists => _setlist;
    public RepertoireViewModel Repertoire => _repertoire;
    public SetlistSongViewModel SetlistSongs => _setlistSongs;

    private readonly RepertoireViewModel _repertoire;
    private readonly SetlistViewModel _setlist;
    private readonly SetlistSongViewModel _setlistSongs;

    public MainViewModel(
        RepertoireViewModel repertoire,
        SetlistViewModel setlist,
        SetlistSongViewModel setlistSongs
    ) {
        _repertoire = repertoire;
        _setlist = setlist;
        _setlistSongs = setlistSongs;
        CurrentView = _repertoire;
    }
}
