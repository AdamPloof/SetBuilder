# Editing Setlist Names in a Modal Window

## 1. Overview

Introduce a dedicated `EditSetlistWindow` and `EditSetlistViewModel` to handle editing a setlist's name.

The modal will edit only properties belonging directly to the setlist. A future `Notes` property would fit naturally into this form. Managing the relationship between `Setlist` and `SetSong` will remain a separate feature.

The lifetime of the modal window defines the editing session, eliminating the need for the inline editing state used in `RepertoireViewModel`.

## 2. Separation of responsibilities

| Component | Responsibilities |
|---|---|
| `SetlistView` | Display setlists, open the modal, and receive its result. |
| `SetlistViewModel` | Manage the collection of setlists, coordinate persistence, and apply confirmed edits. |
| `EditSetlistWindow` | Present the edit form and manage the dialog's lifecycle. |
| `EditSetlistViewModel` | Maintain temporary form values, validate input, and handle Save and Cancel commands. |
| `Setlist` | Represent the persisted domain entity. |

### SetlistViewModel

Retain the existing properties and commands.

| Member | Purpose |
|---|---|
| `Title` | Page title |
| `Setlists` | Collection displayed in the `ListBox` |
| `NewSetlistName` | Input for creating a setlist |
| `IsBusy` | Indicates an ongoing database operation |
| `ErrorMessage` | Communicates database operation failures |
| `LoadSetlistsCommand` | Retrieves setlists |
| `AddSetlistCommand` | Creates a setlist |
| `RemoveSetlistCommand` | Deletes a setlist |

Add a public asynchronous method to persist confirmed edits.

```csharp
public Task UpdateSetlistAsync(int setlistId, string name)
```

This method should locate the setlist, validate the submitted name, persist the change, and refresh the displayed collection.

There is no need to introduce the following properties or commands from the inline editing pattern.

- `IsEditing`
- `UpdatedSetlistName`
- `CancelEditCommand`
- A property tracking the setlist currently being edited

The view model should remain unaware of Avalonia windows and how the edit form is presented.

### EditSetlistViewModel

Create a separate view model for each editing session.

| Member | Purpose |
|---|---|
| `Name` | Observable, editable copy of the existing name |
| `SaveCommand` | Confirm valid changes |
| `CancelCommand` | Discard changes |
| `CloseRequested` | Notify the window that editing has finished and provide the result |

Initialize the view model with the existing setlist's name. Use `CanExecute` to disable Save when the name is blank or unchanged after trimming.

**Avoid binding the form directly to the existing `Setlist` entity.** The current database context tracks that entity. Editing a separate copy ensures that Cancel requires no rollback and prevents unfinished edits from being persisted accidentally.

The edit view model requires no database dependency or knowledge of `SetSong`.

#### Documentation

- [CommunityToolkit.Mvvm — ObservableProperty](https://learn.microsoft.com/en-us/dotnet/communitytoolkit/mvvm/generators/observableproperty)
- [CommunityToolkit.Mvvm — RelayCommand and CanExecute](https://learn.microsoft.com/en-us/dotnet/communitytoolkit/mvvm/generators/relaycommand)

## 3. Relationship between views and view models

```text
MainWindow
    │
    └── SetlistView
            │
            ├── DataContext → SetlistViewModel
            │                       │
            │                       └── Database operations
            │
            └── Opens → EditSetlistWindow
                            │
                            └── DataContext → EditSetlistViewModel
                                                  │
                                                  └── Temporary form state
```

### SetlistView

Add an Edit button immediately before the existing remove button in the `ListBox` item template. Expand the row's grid to three columns.

```text
┌────────────────────────────────────────────┐
│ Friday Night                  [Edit] [X]   │
├────────────────────────────────────────────┤
│ Saturday Afternoon            [Edit] [X]   │
└────────────────────────────────────────────┘
```

Use a `Click` event handler in `SetlistView.axaml.cs` to open the dialog. Opening a window is a presentation responsibility, making this an appropriate use of code-behind within MVVM.

The handler should perform the following steps.

1. Retrieve the clicked button's `DataContext`, which is the corresponding `Setlist`.
2. Retrieve the `SetlistViewModel` from the parent view's `DataContext`.
3. Resolve the containing window using `TopLevel.GetTopLevel(this)` and check that it is a `Window`.
4. Create an `EditSetlistViewModel` initialized with the current name.
5. Create an `EditSetlistWindow` and assign its `DataContext`.
6. Open the window using `ShowDialog<string?>(owner)`.
7. Await the result and call `UpdateSetlistAsync` if a name was returned.

The central portion of the handler would look like this.

```csharp
var dialog = new EditSetlistWindow {
    DataContext = new EditSetlistViewModel(setlist.Name)
};

string? updatedName = await dialog.ShowDialog<string?>(owner);

if (updatedName is not null) {
    await viewModel.UpdateSetlistAsync(setlist.Id, updatedName);
}
```

Disable the Edit button while `SetlistViewModel.IsBusy` is true.

#### Documentation

- [Avalonia — Working with dialogs](https://docs.avaloniaui.net/docs/how-to/dialogs-how-to)
- [Avalonia — Window and ShowDialog](https://docs.avaloniaui.net/controls/primitives/window)

### EditSetlistWindow

Create a new Avalonia `Window` containing a simple form.

```text
┌──────────────────────────────────────────┐
│ Edit Setlist                          ×  │
│                                          │
│ Setlist Name                             │
│ ┌──────────────────────────────────────┐ │
│ │ Friday Night                         │ │
│ └──────────────────────────────────────┘ │
│                                          │
│                    [ Cancel ]  [ Save ]  │
└──────────────────────────────────────────┘
```

- Declare `x:DataType="vm:EditSetlistViewModel"` for compiled bindings.
- Bind the `TextBox` to `Name`.
- Bind the buttons to `SaveCommand` and `CancelCommand`.
- Center the window over its owner.
- Support Enter to save and Escape to cancel.

The window's code-behind should listen for the view model's `CloseRequested` event and call Avalonia's `Close(result)` method.

| User action | Dialog result |
|---|---|
| Save | Trimmed setlist name |
| Cancel | `null` |
| Close window | `null` |

This keeps the edit view model independent of Avalonia's `Window` class.

#### Documentation

- [Avalonia — Compiled bindings](https://docs.avaloniaui.net/docs/data-binding/compiled-bindings)
- [Avalonia — Window API](https://docs.avaloniaui.net/controls/primitives/window)

## 4. Saving changes and refreshing the UI

When the modal returns a valid result, `SetlistViewModel.UpdateSetlistAsync` should follow the existing asynchronous database operation pattern.

1. Set `IsBusy` and clear `ErrorMessage`.
2. Find the setlist by its ID.
3. Preserve its original name and apply the validated new name.
4. Call `SaveChangesAsync()`.
5. Refresh the affected row in the observable collection.
6. On failure, restore the original name and tracked state, and report the error through `ErrorMessage`.
7. Reset `IsBusy` in a `finally` block.

Only update the `Name` property. The `Songs` navigation property should remain untouched throughout the operation.

**Refreshing the row requires a change notification.** The current `Setlist` model does not implement `INotifyPropertyChanged`. Changing its `Name` alone will not reliably refresh the displayed text.

Reassign the updated item at its existing index in `_setlists` to trigger a collection change notification. This preserves the existing Core model and avoids introducing UI dependencies.

Add an error message display to `SetlistView`, since the existing `ErrorMessage` property is currently unbound.

This design closes the modal before persistence. If saving fails, the original name remains visible and the error appears on the main view.

### Documentation

- [Avalonia — Binding to a collection](https://docs.avaloniaui.net/docs/data-binding/how-to-bind-to-a-collection)
- [EF Core — Change tracking](https://learn.microsoft.com/en-us/ef/core/change-tracking/)

## 5. Implementation and verification

### Implementation order

1. Create `EditSetlistViewModel` with temporary state, validation, and commands.
2. Create `EditSetlistWindow` and wire up its bindings and dialog result.
3. Implement `UpdateSetlistAsync` in `SetlistViewModel`.
4. Add the Edit button and modal presentation logic to `SetlistView`.
5. Add error feedback and verify the complete interaction.

No changes to `MainViewModel`, application navigation, dependency injection registrations, Core models, or the database schema should be necessary.

### Verification

- Edit opens the correct setlist regardless of `ListBox` selection.
- The modal prevents interaction with the parent window.
- The existing name is populated when the dialog opens.
- Blank and unchanged names disable Save.
- Cancel, Escape, and closing the window discard changes.
- Save immediately updates the displayed name and persists across application restarts.
- A failed database update preserves the original name and displays an error.
- Editing leaves the new-setlist input untouched.
- Renaming a setlist preserves all associated `SetSong` records, including their order and notes.
- Existing Add and Remove functionality continues to work.

### Future extension

When a `Notes` property is introduced, add its corresponding observable property and input control to the edit form. At that point, replace the `string?` dialog result with a dedicated result type containing both editable values.

```csharp
public record SetlistEditResult(string Name, string? Notes);
```

The overall relationship between the views and view models can remain unchanged. Song membership and ordering will continue to be managed independently.
