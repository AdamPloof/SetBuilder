# Repository Guidelines

## Project Structure

`SetBuilder.slnx` contains two .NET 10 projects under `src/`. `SetBuilder.UI` is the Avalonia desktop application. Put AXAML views and their code-behind in `Views/`, presentation state and commands in `ViewModels/`, and icons and other UI resources in `Assets/`. Wire up the main window and its view model in `App.axaml.cs`.

`SetBuilder.Core` is a plain class library for domain models, validation, and application logic. The UI references Core. Keep Core independent of Avalonia and CommunityToolkit.Mvvm so its logic can run without a desktop session.

## Build and Run

Use the .NET 10 SDK and run these commands from the solution root.

- `dotnet build SetBuilder.slnx` restores NuGet dependencies and builds both projects.
- `dotnet run --project src/SetBuilder.UI` starts the desktop app.
- `dotnet build src/SetBuilder.Core` builds the core library on its own.

## Coding Style

Use four-space indentation, file-scoped C# namespaces, and PascalCase for public types and members. Match views and view models by feature name, such as `MainWindow.axaml` and `MainViewModel.cs`. Declare the view model type with `x:DataType` for compiled bindings. Use CommunityToolkit.Mvvm for observable properties and commands.

Use Google's [C# Style Guide](https://google.github.io/styleguide/csharpguide.html) as general guide, particularly regarding organization within classes.

## Testing and Pull Requests

The starter solution has no test project. Verify UI changes by running the app and exercising the affected bindings and commands. When adding automated tests for domain behavior, reference Core directly so the tests can run without opening a window.

Use short, descriptive commit subjects. In a pull request, explain the behavior change and how you verified it, link related issues when available, and include screenshots for visible UI changes.
