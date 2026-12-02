using AgroMG.Mobile.ViewModels;

namespace AgroMG.Mobile.Views;

public sealed class ClientsPage : ContentPage
{
    public ClientsPage(ClientsViewModel viewModel)
    {
        BindingContext = viewModel;
        Title = "Clientes";

        var name = new Entry { Placeholder = "Nombre o razón social" };
        name.SetBinding(Entry.TextProperty, nameof(viewModel.Name));
        var rfc = new Entry { Placeholder = "RFC (opcional)" };
        rfc.SetBinding(Entry.TextProperty, nameof(viewModel.Rfc));
        var address = new Entry { Placeholder = "Domicilio" };
        address.SetBinding(Entry.TextProperty, nameof(viewModel.Address));
        var phone = new Entry { Placeholder = "Teléfono" , Keyboard = Keyboard.Telephone };
        phone.SetBinding(Entry.TextProperty, nameof(viewModel.Phone));
        var error = ErrorLabel(nameof(viewModel.ErrorMessage));
        var clients = new CollectionView { SelectionMode = SelectionMode.Single, ItemTemplate = new DataTemplate(() => ClientRow()) };
        clients.SetBinding(ItemsView.ItemsSourceProperty, nameof(viewModel.Clients));
        clients.SelectionChanged += (_, args) => viewModel.SelectedClient = args.CurrentSelection.FirstOrDefault() as AgroMG.Domain.DTOs.ClientDto;

        Content = new ScrollView
        {
            Content = new VerticalStackLayout
            {
                Padding = 18,
                Spacing = 12,
                Children =
                {
                    new Label { Text = "Directorio de clientes", FontSize = 24, FontAttributes = FontAttributes.Bold, Style = ThemeStyles.PrimaryText },
                    new Label { Text = "Selecciona un registro para editarlo o desactivarlo.", FontSize = 13, Style = ThemeStyles.SecondaryText },
                    name, rfc, address, phone, error,
                    ActionButton("Guardar cliente", viewModel.SaveCommand),
                    ActionButton("Limpiar", viewModel.ClearCommand, secondary: true),
                    ActionButton("Desactivar seleccionado", viewModel.DeactivateCommand, secondary: true),
                    ActionButton("Actualizar lista", viewModel.LoadCommand, secondary: true),
                    clients
                }
            }
        };

        Loaded += (_, _) => viewModel.LoadCommand.Execute(null);
    }

    private static View ClientRow() => new Border
    {
        StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = 12 },
        Padding = 12,
        Margin = new Thickness(0, 4),
        Content = new VerticalStackLayout
        {
            Spacing = 3,
            Children =
            {
                CreateBoundLabel("Name", true),
                CreateBoundLabel("Phone", false)
            }
        }
    };

    private static Label CreateBoundLabel(string propertyName, bool isHeading)
    {
        var label = new Label
        {
            FontAttributes = isHeading ? FontAttributes.Bold : FontAttributes.None,
            FontSize = isHeading ? 14 : 13,
            Style = isHeading ? ThemeStyles.PrimaryText : ThemeStyles.SecondaryText
        };
        label.SetBinding(Label.TextProperty, propertyName);
        return label;
    }

    private static Label ErrorLabel(string propertyName)
    {
        var label = new Label { Style = ThemeStyles.ErrorText, FontSize = 13 };
        label.SetBinding(Label.TextProperty, propertyName);
        return label;
    }

    private static Button ActionButton(string text, System.Windows.Input.ICommand command, bool secondary = false)
    {
        var button = new Button
        {
            Text = text,
            HeightRequest = 48,
            CornerRadius = 10,
            Style = secondary ? ThemeStyles.SecondaryActionButton : ThemeStyles.PrimaryActionButton
        };
        button.Command = command;
        return button;
    }
}
