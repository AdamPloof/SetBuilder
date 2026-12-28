using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

using SetBuilder.UI.ViewModels;
using SetBuilder.UI.Views;
using SetBuilder.UI.Services;
using SetBuilder.Core.Data;

namespace SetBuilder.UI;

public partial class App : Application {
    public override void Initialize() {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted() {
        IServiceCollection services = new ServiceCollection();
        ConfigureServices(services);
        ServiceProvider serviceProvider = services.BuildServiceProvider();

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop) {
            desktop.MainWindow = new MainWindow {
                DataContext = serviceProvider.GetRequiredService<MainViewModel>(),
            };
        }

        base.OnFrameworkInitializationCompleted();
    }

    private void ConfigureServices(IServiceCollection services) {        
        services.AddLogging(builder => {
            builder.SetMinimumLevel(LogLevel.Debug);
            builder.AddSimpleConsole(opts => {
                opts.SingleLine = true;
                opts.TimestampFormat = "HH:mm:ss";
            });
        });

        // ViewModels
        services.AddSingleton<MainViewModel>();
        services.AddTransient<RepertoireViewModel>();
        services.AddTransient<SetlistViewModel>();
        services.AddTransient<SetlistSongViewModel>();

        // Database services
        services.AddSingleton(SetBuilderDbContextFactory.CreateOptions());
        services.AddDbContextFactory<SetBuilderDbContext>();
        services.AddTransient<ISongRepository, SongRepository>();
    }
}
