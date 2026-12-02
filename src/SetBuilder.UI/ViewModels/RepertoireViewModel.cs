using System.Collections.Generic;
using System.Collections.ObjectModel;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using SetBuilder.Core.Models;
using SetBuilder.Core.Data;

namespace SetBuilder.UI.ViewModels;

public class RepertoireViewModel : ViewModelBase {
    private readonly ISongRepository _songRepo;
    private readonly ObservableCollection<Song> _songs = new();

    public string Title => "Repertoire";

    public ReadOnlyObservableCollection<Song> Songs { get; }

    public RepertoireViewModel(ISongRepository songRepo) {
        _songRepo = songRepo;
        Songs = new ReadOnlyObservableCollection<Song>(_songs);
    }

    public void LoadSongs() {
        List<Song> songs = _songRepo.ListSongs();
        _songs.Clear();
        foreach (Song song in songs) {
            _songs.Add(song);
        }
    }
}
