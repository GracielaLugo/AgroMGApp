using AgroMG.Mobile.Views;
using Microsoft.Extensions.DependencyInjection;

namespace AgroMG.Mobile.Services;

public sealed class ShellNavigationService(IServiceProvider services) : IAppNavigationService
{
    public Task ShowAuthenticatedAreaAsync()
    {
        var window = Application.Current?.Windows.FirstOrDefault()
            ?? throw new InvalidOperationException("No hay una ventana activa para mostrar la aplicación.");
        window.Page = services.GetRequiredService<AppShell>();
        return Task.CompletedTask;
    }

    public Task NavigateToAsync(string route) => Shell.Current.GoToAsync(route);
}
