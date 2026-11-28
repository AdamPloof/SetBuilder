# Avalonia MVVM Setup Checklist

This checklist creates a desktop app with Avalonia and CommunityToolkit.Mvvm. Run the project commands from an empty directory and replace `MyApp` with your project name.

## 1. Check the SDK and install the template

These commands use .NET 10. Check that a 10.x SDK is installed and install the templates if `avalonia.mvvm` is missing.

```sh
dotnet --list-sdks
dotnet new list avalonia
dotnet new install Avalonia.Templates
```

Use `dotnet new avalonia.mvvm --help` to check the framework options in your installed template.

## 2. Create the solution and projects

```sh
dotnet new sln -n MyApp --format slnx
dotnet new avalonia.mvvm -n MyApp.UI -o src/MyApp.UI -f net10.0 -m CommunityToolkit --remove-view-locator --no-restore --no-update-check
dotnet new classlib -n MyApp.Core -o src/MyApp.Core -f net10.0 --no-restore
dotnet sln MyApp.slnx add src/MyApp.UI src/MyApp.Core
dotnet add src/MyApp.UI reference src/MyApp.Core
dotnet new gitignore
```

- **UI** holds AXAML views, view models, and assets. The starter app assigns the main window's view model explicitly in `App.axaml.cs`, so it can omit the template's view locator.
- **Core** holds domain models, validation, and application logic. Keep it independent of Avalonia so you can test its behavior without opening a window. Delete the generated `Class1.cs` when you add your own code.

## 3. Build and run

```sh
dotnet build MyApp.slnx
dotnet run --project src/MyApp.UI
```

The build restores NuGet packages. Confirm that the starter window opens and try editing its greeting text box.
