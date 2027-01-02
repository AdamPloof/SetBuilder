using System;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace SetBuilder.UI.ViewModels;

public partial class EditSetlistSongViewModel : ViewModelBase {
    public event EventHandler<string?>? CloseDialog;

    public string Title { get; init; }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SubmitCommand))]
    public partial string Note { get; set; } = string.Empty;

    private readonly string _originalNote;

    public EditSetlistSongViewModel(string title, string originalNote) {
        Title = title;
        _originalNote = originalNote;
        Note = originalNote;
    }

    public bool CanSubmit() => _originalNote != Note;

    [RelayCommand(CanExecute = nameof(CanSubmit))]
    public void Submit() {
        CloseDialog?.Invoke(this, Note.Trim());
    }

    [RelayCommand]
    public void Cancel() {
        CloseDialog?.Invoke(this, null);
    }
}
