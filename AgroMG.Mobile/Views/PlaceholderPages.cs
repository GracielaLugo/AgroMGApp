using AgroMG.Mobile.Services;
using AgroMG.Mobile.ViewModels;

namespace AgroMG.Mobile.Views;

public abstract class PlaceholderPage : ContentPage
{
    protected PlaceholderPage(string title, string description)
    {
        Title = title;
        Content = new VerticalStackLayout
        {
            Padding = new Thickness(24),
            Spacing = 12,
            Children =
            {
                new Label { Text = title, FontSize = 26, FontAttributes = FontAttributes.Bold, Style = ThemeStyles.PrimaryText },
                new Label { Text = description, FontSize = 15, Style = ThemeStyles.SecondaryText, LineBreakMode = LineBreakMode.WordWrap }
            }
        };
    }
}

public sealed class NotesPage : PlaceholderPage
{
    public NotesPage(IAppNavigationService navigation) : base("Notas de remisión", "Consulta y registra notas; el almacenamiento se habilitará al integrar los endpoints de notas.")
    {
        var button = new Button { Text = "Nueva nota", HeightRequest = 52, Style = ThemeStyles.PrimaryActionButton };
        button.Command = new Command(async () => await navigation.NavigateToAsync("nueva-nota"));
        if (Content is VerticalStackLayout layout) layout.Children.Add(button);
    }
}

public sealed class PaymentsPage() : PlaceholderPage("Abonos", "El módulo de registro y aplicación de pagos requiere los endpoints de abonos y sus reglas de saldo.");
public sealed class ReportsPage() : PlaceholderPage("Reportes", "Los reportes y exportaciones a Excel/PDF se habilitarán cuando estén disponibles las consultas de la API.");
public sealed class BillingPage() : PlaceholderPage("Preparar facturación", "Selecciona notas completas del mismo cliente y consolida productos cuando la API de facturación esté habilitada.");

public sealed class NewNotePage : ContentPage
{
    public NewNotePage(NewNoteViewModel viewModel)
    {
        BindingContext = viewModel;
        Title = "Nueva nota";
        var folio = new Entry { Placeholder = "Folio" };
        folio.SetBinding(Entry.TextProperty, nameof(viewModel.Folio));
        var client = new Entry { Placeholder = "Cliente" };
        client.SetBinding(Entry.TextProperty, nameof(viewModel.ClientName));
        var total = new Entry { Placeholder = "Total declarado", Keyboard = Keyboard.Numeric };
        total.SetBinding(Entry.TextProperty, nameof(viewModel.DeclaredTotal));
        var photoStatus = new Label { FontSize = 13, Style = ThemeStyles.SecondaryText };
        photoStatus.SetBinding(Label.TextProperty, nameof(viewModel.PhotoStatus));
        var capture = new Button { Text = "Tomar fotografía", HeightRequest = 50, Style = ThemeStyles.SecondaryActionButton };
        capture.SetBinding(Button.CommandProperty, nameof(viewModel.CapturePhotoCommand));
        Content = new ScrollView
        {
            Content = new VerticalStackLayout
            {
                Padding = 18,
                Spacing = 12,
                Children =
                {
                    new Label { Text = "Captura manual o fotográfica", FontSize = 23, FontAttributes = FontAttributes.Bold, Style = ThemeStyles.PrimaryText },
                    folio, client, total,
                    capture,
                    photoStatus,
                    new Label { Text = "El reconocimiento y guardado se añadirán al conectar el servicio de notas. Verifica los datos antes de confirmar.", FontSize = 13, Style = ThemeStyles.SecondaryText, LineBreakMode = LineBreakMode.WordWrap }
                }
            }
        };
    }
}

public sealed class NoteDetailPage : ContentPage
{
    public NoteDetailPage()
    {
        Title = "Detalle de nota";
        Content = new Label
        {
            Text = "Detalle de nota disponible cuando se conecte la API.",
            Margin = new Thickness(24),
            FontSize = 15,
            Style = ThemeStyles.SecondaryText,
            VerticalOptions = LayoutOptions.Start
        };
    }
}
