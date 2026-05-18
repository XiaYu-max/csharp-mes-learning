using Microsoft.Extensions.DependencyInjection;
using Project09.Client.Services;
using Project09.Client.ViewModels;
using System.Windows;

namespace Project09.Client;

public partial class App : Application
{
    private ServiceProvider? _serviceProvider;

    protected override void OnStartup(StartupEventArgs e)
    {
        // DI 容器設定（相當於 Odoo 的 registry 或 Python 的 dependency_injector）
        var services = new ServiceCollection();

        // 註冊 HttpClient（指向後端 API）
        services.AddHttpClient<ProductApiService>(c =>
            c.BaseAddress = new Uri("http://localhost:5000/"));
        services.AddHttpClient<WorkOrderApiService>(c =>
            c.BaseAddress = new Uri("http://localhost:5000/"));

        // 註冊 ViewModel
        services.AddTransient<MainViewModel>();

        _serviceProvider = services.BuildServiceProvider();

        var mainWindow = new MainWindow();
        mainWindow.DataContext = _serviceProvider.GetRequiredService<MainViewModel>();
        mainWindow.Show();
    }
}
