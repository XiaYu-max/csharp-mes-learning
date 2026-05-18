using Microsoft.Extensions.DependencyInjection;
using Project11.Client.Services;
using Project11.Client.ViewModels;
using System.Windows;

namespace Project11.Client;

public partial class App : Application
{
    private ServiceProvider? _sp;

    protected override void OnStartup(StartupEventArgs e)
    {
        var services = new ServiceCollection();
        const string BaseUrl = "http://localhost:5001/";

        services.AddHttpClient<ProductApiService>  (c => c.BaseAddress = new Uri(BaseUrl));
        services.AddHttpClient<WorkOrderApiService>(c => c.BaseAddress = new Uri(BaseUrl));
        services.AddHttpClient<DashboardApiService>(c => c.BaseAddress = new Uri(BaseUrl));
        services.AddTransient<MainViewModel>();

        _sp = services.BuildServiceProvider();

        var win = new MainWindow { DataContext = _sp.GetRequiredService<MainViewModel>() };
        win.Show();
    }
}
