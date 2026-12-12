# CRUD setup cheat sheet
This doc provides an overview of setting up a view model and view to handle CRUD operations on a model in a database.

## Data source setup
- Define a model
- Set up a database (or other data source such as a file)
- Set up a `DbContext`, repository, or service for performing CRUD operations on the backend. We'll call this the entity manager

## ViewModel
The view model is responsible for holding the data that gets presented to the view. It is the intermediary between the view and the backend.

Setup:

- Inject the entity manager into the view model
- Create properties for
    - The collection of entities to list
    - The active entity being edited
    - Properties for each field that can be edited (e.g Title, Name, Description, Amount, etc.). These are used to keep track of the current form state without having to overwrite the copy of the entity in the event of a cancel and to be able to validate the data before saving
    - Flags to indicate that the entities are loaded, actively being edited, or an action is in progress (IsBusy). The `_isLoaded` flag can be a private field. The others should be `ObservableProperty`
    - Error message
- Create `RelayCommand`s for each CRUD action. If an action is a multi-step process (such as clicking an "edit" button to transition a control from a label to an input), add an additional command to change the state of the control and to "start" the operation. This will likely require additional properties to track the state.
- Consider whether a `RelayCommand` should have a `CanExecute` callback. Generally, these should check whether the control is busy and if the required state and data is set in order to execute. For instance, an `AddEntity` command would require that the view model is not busy and that the `NewEntityTitle` is not empty. The `CanExecute` callback is also used by the control in the view to determine if it should be enabled (e.g. a button might render as disabled if the command it is wired to cannot execute).
- Add `NotifyCanExecuteChangedFor` attributes to any `ObservableProperty` that has commands that depend on their value/state to know when they can execute.
- Add `NotifyPropertyChangedFor` attributes to any `ObservableProperty` to other properties that should be recomputed when the `ObservableProperty` changes. 

## View
Here are some general tips related to setting up views that provide UI for CRUD operations.

- Use the `ListBox` control with a `DataTemplate` to display a list of entities
- In list elements, you may need to reference the parent of the list item if you need to bind to a method or property on the view model rather than a property of the entity. For example:

```axaml
<Button
    Grid.Column="1"
    Command="{Binding $parent[ListBox].((vm:RepertoireViewModel)DataContext).RemoveSongCommand}"
    CommandParameter="{Binding Id}"
>
```

> Note: in this example `vm` is the view models namespace declared on the control: `xmlns:vm="using:SetBuilder.UI.ViewModels"`


## Things to keep in mind

- `[ObservableProperty]`s are properties that can trigger some change in the UI when the property changes. This could be things like the values in form fields or flags that indicate a state. Use the `NotifyCanExecuteChangedFor` and `NotifyPropertyChangedFor` to signal commands and other properties to re-check if they can execute or recompute their values, respectively.
- `[RelayCommand]`s should be used as the handlers for CRUD operations. They have the benefit of checking whether they can execute based on the conditions provided in their `CanExecute` callback.

> **A note from the robot on the advantages of using `RelayCommand`**<br />
> [RelayCommand] turns a view model method into an ICommand property that a control can bind to in AXAML. The control can invoke the action, pass a CommandParameter, and use CanExecute to update its enabled state. A regular method needs code-behind or another adapter to connect it to the control’s Command property.
