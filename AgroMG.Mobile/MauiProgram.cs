using AgroMG.Mobile;
using AgroMG.Mobile.Configuration;
using AgroMG.Mobile.Services;
using AgroMG.Mobile.ViewModels;
using AgroMG.Mobile.Views;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace AgroMGApp;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<AgroMG.Mobile.App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        builder.Services.AddSingleton(MobileServiceSettings.FromEnvironment());
        builder.Services.AddSingleton<IUserSessionStore, SecureUserSessionStore>();
        builder.Services.AddTransient<SessionTokenHandler>();
        builder.Services.AddTransient<IAppNavigationService, ShellNavigationService>();
        builder.Services.AddHttpClient<IAuthenticationService, SupabaseAuthenticationService>();
        builder.Services.AddHttpClient<ApiHealthService>(client => client.Timeout = TimeSpan.FromSeconds(8));
        builder.Services.AddHttpClient<IClientService, ClientApiService>(client => client.Timeout = TimeSpan.FromSeconds(15))
            .AddHttpMessageHandler<SessionTokenHandler>();
        builder.Services.AddHttpClient<IProductService, ProductApiService>(client => client.Timeout = TimeSpan.FromSeconds(15))
            .AddHttpMessageHandler<SessionTokenHandler>();
        builder.Services.AddTransient<IPhotoCaptureService, MediaPickerPhotoCaptureService>();

        builder.Services.AddTransient<LoginViewModel>();
        builder.Services.AddTransient<DashboardViewModel>();
        builder.Services.AddTransient<ClientsViewModel>();
        builder.Services.AddTransient<ProductsViewModel>();
        builder.Services.AddTransient<NewNoteViewModel>();
        builder.Services.AddTransient<LoginPage>();
        builder.Services.AddTransient<DashboardPage>();
        builder.Services.AddTransient<ClientsPage>();
        builder.Services.AddTransient<ProductsPage>();
        builder.Services.AddTransient<NotesPage>();
        builder.Services.AddTransient<PaymentsPage>();
        builder.Services.AddTransient<ReportsPage>();
        builder.Services.AddTransient<BillingPage>();
        builder.Services.AddTransient<NewNotePage>();
        builder.Services.AddTransient<NoteDetailPage>();
        builder.Services.AddTransient<AppShell>();

#if DEBUG
        builder.Logging.AddDebug();
#endif
        return builder.Build();
    }
}
