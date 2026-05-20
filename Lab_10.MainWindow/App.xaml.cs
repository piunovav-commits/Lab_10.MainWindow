using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using Lab_10.Services;

namespace Lab_10;

public partial class App : Application
{
    private ServiceProvider? _serviceProvider;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var services = new ServiceCollection();

        // Singleton: сервис диалогов не хранит состояние,
        // поэтому достаточно одного экземпляра на всё приложение.
        services.AddSingleton<IDialogService, DialogService>();

        // Transient: ViewModel создаётся заново при каждом запросе.
        // Это удобно для будущей навигации.
        services.AddTransient<ViewModel>();

        // Singleton: главное окно существует в одном экземпляре.
        // DataContext назначается через DI-контейнер.
        services.AddSingleton<MainWindow>(sp =>
        {
            var window = new MainWindow();
            window.DataContext = sp.GetRequiredService<ViewModel>();
            return window;
        });

        _serviceProvider = services.BuildServiceProvider();

        var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
        mainWindow.Show();
    }
}