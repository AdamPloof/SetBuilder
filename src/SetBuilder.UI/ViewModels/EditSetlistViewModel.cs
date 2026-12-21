using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace SetBuilder.UI.ViewModels;

public partial class EditSetlistViewModel : ViewModelBase {
    public event EventHandler<string?>? CloseDialog;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SubmitCommand))]
    public partial string SetlistName { get; set; } = string.Empty;

    private readonly string _originalName;

    public EditSetlistViewModel(string originalName) {
        _originalName = originalName;
        SetlistName = originalName;
    }

    public bool CanSubmit() => !string.IsNullOrWhiteSpace(SetlistName)
        && SetlistName != _originalName;

    [RelayCommand(CanExecute = nameof(CanSubmit))]
    private void Submit() {
        CloseDialog?.Invoke(this, SetlistName.Trim());
    }

    [RelayCommand]
    private void Cancel() {
        CloseDialog?.Invoke(this, null);
    }
}
