# Dynamic views in Avalonia

A `UserControl` is the reusable view, like a partial template in a web framework. A `ContentControl` is the slot in the parent view. A `DataTemplate` tells Avalonia which view to put in that slot for the selected view model.

## 1. Create the view models

In `src/SetBuilder.UI/ViewModels/`, add `RepertoireViewModel.cs` and `SetlistsViewModel.cs`. Put both classes in `SetBuilder.UI.ViewModels`.

```csharp
namespace SetBuilder.UI.ViewModels;

public class RepertoireViewModel : ViewModelBase
{
    public string Title => "Repertoire";
}
```

Use the same pattern for `SetlistsViewModel` with `"Setlists"` as its title. The titles give you an easy way to verify which view is active.

## 2. Create the reusable views

In `src/SetBuilder.UI/Views/`, add `RepertoireView.axaml`.

```xml
<UserControl xmlns="https://github.com/avaloniaui"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:vm="using:SetBuilder.UI.ViewModels"
             x:Class="SetBuilder.UI.Views.RepertoireView"
             x:DataType="vm:RepertoireViewModel">
    <TextBlock Text="{Binding Title}" />
</UserControl>
```

Add `RepertoireView.axaml.cs`.

```csharp
using Avalonia.Controls;

namespace SetBuilder.UI.Views;

public partial class RepertoireView : UserControl
{
    public RepertoireView()
    {
        InitializeComponent();
    }
}
```

Repeat for `SetlistsView.axaml` and `SetlistsView.axaml.cs`. Use `SetlistsView` for the class and constructor and `vm:SetlistsViewModel` for `x:DataType`. The template supplies the runtime `DataContext`. The `x:DataType` declaration lets Avalonia check bindings at compile time. [Avalonia compiled bindings](https://docs.avaloniaui.net/docs/data-binding/compiled-bindings)

## 3. Track the selected view model

Add `using CommunityToolkit.Mvvm.Input;` to `MainViewModel.cs`, then add these members inside the existing partial class.

```csharp
private readonly RepertoireViewModel _repertoire = new();
private readonly SetlistsViewModel _setlists = new();

public MainViewModel()
{
    CurrentView = _repertoire;
}

[ObservableProperty]
public partial ViewModelBase CurrentView { get; set; }

[RelayCommand]
private void ShowRepertoire() => CurrentView = _repertoire;

[RelayCommand]
private void ShowSetlists() => CurrentView = _setlists;
```

Repertoire opens by default. Reusing the two view models preserves state stored in them across switches. The observable property refreshes the content binding when the selection changes, and the toolkit generates `ShowRepertoireCommand` and `ShowSetlistsCommand` from the two methods. [MVVM Toolkit RelayCommand](https://learn.microsoft.com/en-us/dotnet/communitytoolkit/mvvm/generators/relaycommand)

## 4. Connect the buttons and content slot

In `MainWindow.axaml`, add `xmlns:views="using:SetBuilder.UI.Views"` to the root `Window` and update the existing buttons.

```xml
<Button Content="Repertoire" Command="{Binding ShowRepertoireCommand}" />
<Button Content="Setlists" Command="{Binding ShowSetlistsCommand}" />
```

Replace the `<!-- Main content -->` comment inside the `Grid.Row="1"` border with this slot.

```xml
<ContentControl Content="{Binding CurrentView}"
                HorizontalContentAlignment="Stretch"
                VerticalContentAlignment="Stretch">
    <ContentControl.DataTemplates>
        <DataTemplate DataType="{x:Type vm:RepertoireViewModel}">
            <views:RepertoireView />
        </DataTemplate>
        <DataTemplate DataType="{x:Type vm:SetlistsViewModel}">
            <views:SetlistsView />
        </DataTemplate>
    </ContentControl.DataTemplates>
</ContentControl>
```

The commands and `CurrentView` come from the window's existing `MainViewModel`. Avalonia matches `CurrentView` by its runtime type and passes that instance to the child view as its `DataContext`. To add another section, create its view and view model, register the pair in `DataTemplates`, and bind a button to a command that selects it. [Avalonia ContentControl](https://docs.avaloniaui.net/controls/data-display/contentcontrol)

## 5. Verify the switch

From the solution root, run the following after wiring up the views.

```sh
dotnet build SetBuilder.slnx
dotnet run --project src/SetBuilder.UI
```

Confirm that Repertoire appears on launch, Setlists appears when clicked, and Repertoire returns when clicked again. Click the active button twice and check that the same title stays visible. The header should stay visible throughout.

## Future considerations

The same content slot can host more pages as SetBuilder grows. Revisit these parts of the setup when the number of destinations or the cost of opening them increases.

- **Template registration.** Keep the mappings in `ContentControl.DataTemplates` while only the main content slot uses them. If several hosts need the same mappings, move them to `Application.DataTemplates` in `App.axaml`. If maintaining a long list of mappings becomes repetitive, consider a `ViewLocator` that pairs view models and views by naming convention. [Avalonia view locator guide](https://docs.avaloniaui.net/docs/data-templates/view-locator)
- **Navigation.** Keep dedicated buttons for frequently used sections like Repertoire and Setlists. If you add a menu with many destinations, bind it to a collection of navigation entries and have each entry pass its destination to a shared navigation command. That command selects the corresponding view model and assigns it to `CurrentView`.
- **Page lifetime.** The example creates both view models at startup and reuses them. If some pages are expensive to initialize, create their view models on first visit. Retain instances for pages that should preserve state across switches, such as filters or unsaved edits. Recreate pages on later visits when a fresh state is appropriate.
