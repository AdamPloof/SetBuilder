using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using SetBuilder.UI.ViewModels;

namespace SetBuilder.UI.Views;

public partial class EditSetlistSongWindow : Window {
    public EditSetlistSongWindow() {
        InitializeComponent();
    }

    protected override void OnOpened(EventArgs args) {
        base.OnOpened(args);
        if (DataContext is EditSetlistSongViewModel vm) {
            vm.CloseDialog += OnCloseDialog;
        }
    }

    protected override void OnClosed(EventArgs args) {
        if (DataContext is EditSetlistSongViewModel vm) {
            vm.CloseDialog -= OnCloseDialog;
        }

        base.OnClosed(args);
    }

    private void OnCloseDialog(object? sender, string? result) {
        Close(result);
    }
}
