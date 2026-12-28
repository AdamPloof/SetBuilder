using System.Threading.Tasks;
using System.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using SetBuilder.Core.Data;
using SetBuilder.Core.Models;

namespace SetBuilder.UI.ViewModels;

public partial class MainViewModel : ViewModelBase {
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

        _setlist.PropertyChanged += OnSelectedSetlistChanged;
        _repertoire.PropertyChanged += OnSelectedSongChanged;
    }

    private bool CanAddSongToSetlist() => _setlist.SelectedSetlist is not null
        && _repertoire.SelectedSong is not null;

    [RelayCommand(CanExecute = nameof(CanAddSongToSetlist))]
    private async Task AddSongToSetlistAsync() {
        Song? selectedSong = _repertoire.SelectedSong;
        if (selectedSong is null) {
            return;
        }

        Setlist? selectedSetlist = _setlist.SelectedSetlist;
        if (selectedSetlist is null) {
            return;
        }

        await _setlistSongs.AddSongToSetlist(selectedSong, selectedSetlist);
    }

    private void OnSelectedSongChanged(object? sender, PropertyChangedEventArgs args) {
        if (args.PropertyName == nameof(RepertoireViewModel.SelectedSong)) {
            AddSongToSetlistCommand.NotifyCanExecuteChanged();
        }
    }

    private async void OnSelectedSetlistChanged(object? sender, PropertyChangedEventArgs args) {
        if (args.PropertyName == nameof(SetlistViewModel.SelectedSetlist)) {
            AddSongToSetlistCommand.NotifyCanExecuteChanged();
            await _setlistSongs.SetSetlistAsync(_setlist.SelectedSetlist);
        }
    }
}
