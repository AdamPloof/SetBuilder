using System;
using System.Linq;
using System.Collections.ObjectModel;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using SetBuilder.Core.Data;
using SetBuilder.Core.Models;

namespace SetBuilder.UI.ViewModels;

public partial class SetlistViewModel : ViewModelBase {
    public string Title => "Setlist";

    public ReadOnlyObservableCollection<Setlist> Setlists { get; }

    [ObservableProperty]
    public partial Setlist? SelectedSetlist { get; set; }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(AddSetlistCommand))]
    public partial string NewSetlistName { get; set; } = string.Empty;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(LoadSetlistsCommand))]
    [NotifyCanExecuteChangedFor(nameof(AddSetlistCommand))]
    [NotifyCanExecuteChangedFor(nameof(RemoveSetlistCommand))]
    public partial bool IsBusy { get; private set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ShowError))]
    public partial string? ErrorMessage { get; private set; }

    public bool ShowError => !string.IsNullOrWhiteSpace(ErrorMessage);

    private readonly SetBuilderDbContext _db;
    private readonly ObservableCollection<Setlist> _setlists = new();
    private bool _isLoaded = false;

    public SetlistViewModel(SetBuilderDbContext db) {
        _db = db;
        Setlists = new ReadOnlyObservableCollection<Setlist>(_setlists);
    }

    public async Task EnsureLoadedAsync() {
        if (!_isLoaded && !IsBusy) {
            await LoadSetlistsCommand.ExecuteAsync(null);
        }
    }

    [RelayCommand(CanExecute = nameof(CanManageSetlists))]
    private async Task LoadSetlistsAsync() {
        IsBusy = true;
        ErrorMessage = null;
        try {
            List<Setlist> setlists = await _db.Setlists.ToListAsync();
            _setlists.Clear();
            foreach (Setlist setlist in setlists) {
                _setlists.Add(setlist);
            }

            _isLoaded = true;
        } catch (Exception e) {
            ErrorMessage = $"Could not load repertoire. Error: {e.Message}";
        } finally {
            IsBusy = false;
        }
    }

    [RelayCommand(CanExecute = nameof(CanAddSetlist))]
    private async Task AddSetlistAsync() {
        string submittedName = NewSetlistName;
        if (string.IsNullOrWhiteSpace(submittedName)) {
            return;
        }

        IsBusy = true;
        ErrorMessage = null;
        try {
            Setlist setlist = new Setlist() { Name = submittedName.Trim() };
            await _db.Setlists.AddAsync(setlist);
            await _db.SaveChangesAsync();
            _setlists.Add(setlist);

            if (setlist.Name == NewSetlistName) {
                NewSetlistName = string.Empty;
            }
        } catch (Exception e) {
            ErrorMessage = $"Unable to save new setlist. Error: {e.Message}";
        } finally {
            IsBusy = false;
        }
    }

    [RelayCommand(CanExecute = nameof(CanManageSetlists))]
    private async Task UpdateSetlistAsync(SetlistUpdateRequest request) {
        if (string.IsNullOrWhiteSpace(request.Name)) {
            return;
        }

        IsBusy = true;
        ErrorMessage = null;
        try {
            Setlist? setlist = await _db.Setlists.FindAsync(request.SetlistId);
            if (setlist is null) {
                throw new ArgumentException(
                    $"Could not update setlist. No setlist found for ID: {request.SetlistId}"
                );
            }

            setlist.Name = request.Name;
            await _db.SaveChangesAsync();
            int setlistIdx = _setlists.IndexOf(setlist);
            if (setlistIdx > -1) {
                _setlists[setlistIdx] = setlist;
            }
        } catch (Exception e) {
            ErrorMessage = e.Message;
        } finally {
            IsBusy = false;
        }
    }

    [RelayCommand(CanExecute = nameof(CanRemoveSetlist))]
    private async Task RemoveSetlistAsync(int setlistId) {
        Setlist? setlist = _setlists.FirstOrDefault(sl => sl.Id == setlistId);
        if (setlist is null) {
            return;
        }

        IsBusy = true;
        ErrorMessage = null;
        try {
            _db.Remove(setlist);
            await _db.SaveChangesAsync();
            for (int i = 0; i < _setlists.Count; i++) {
                if (_setlists[i].Id == setlist.Id) {
                    _setlists.RemoveAt(i);
                }
            }
        } catch (Exception e) {
            ErrorMessage = $"Could not remove setlist. Error: {e.Message}";
        } finally {
            IsBusy = false;
        }
    }

    private bool CanManageSetlists() => !IsBusy;
    private bool CanAddSetlist() => !IsBusy && !string.IsNullOrEmpty(NewSetlistName);
    private bool CanRemoveSetlist() => !IsBusy && _setlists.Count > 0;
}
