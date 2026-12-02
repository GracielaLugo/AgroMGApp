using AgroMG.Mobile.Views;
using Microsoft.Extensions.DependencyInjection;

namespace AgroMG.Mobile;

public partial class AppShell : Shell
{
    public AppShell(IServiceProvider services)
    {
        InitializeComponent();

        var tabs = new TabBar();
        tabs.Items.Add(CreateTab("Inicio", "dashboard", services.GetRequiredService<DashboardPage>()));
        tabs.Items.Add(CreateTab("Clientes", "clientes", services.GetRequiredService<ClientsPage>()));
        tabs.Items.Add(CreateTab("Productos", "productos", services.GetRequiredService<ProductsPage>()));
        tabs.Items.Add(CreateTab("Notas", "notas", services.GetRequiredService<NotesPage>()));
        tabs.Items.Add(CreateTab("Abonos", "abonos", services.GetRequiredService<PaymentsPage>()));
        tabs.Items.Add(CreateTab("Reportes", "reportes", services.GetRequiredService<ReportsPage>()));
        tabs.Items.Add(CreateTab("Facturación", "facturacion", services.GetRequiredService<BillingPage>()));
        Items.Add(tabs);

        Routing.RegisterRoute("nueva-nota", typeof(NewNotePage));
        Routing.RegisterRoute("detalle-nota", typeof(NoteDetailPage));
    }

    private static ShellSection CreateTab(string title, string route, Page page) => new Tab
    {
        Title = title,
        Route = route,
        Items = { new ShellContent { Content = page, Route = route } }
    };
}
