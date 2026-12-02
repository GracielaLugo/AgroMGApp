using AgroMG.Mobile.ViewModels;

namespace AgroMG.Mobile.Views;

public sealed class ProductsPage : ContentPage
{
    public ProductsPage(ProductsViewModel viewModel)
    {
        BindingContext = viewModel;
        Title = "Productos";

        var name = new Entry { Placeholder = "Nombre del producto" };
        name.SetBinding(Entry.TextProperty, nameof(viewModel.Name));
        var presentation = new Entry { Placeholder = "Presentación" };
        presentation.SetBinding(Entry.TextProperty, nameof(viewModel.Presentation));
        var unit = new Entry { Placeholder = "Unidad de medida" };
        unit.SetBinding(Entry.TextProperty, nameof(viewModel.Unit));
        var price = new Entry { Placeholder = "Precio sugerido", Keyboard = Keyboard.Numeric };
        price.SetBinding(Entry.TextProperty, nameof(viewModel.Price));
        var error = new Label { Style = ThemeStyles.ErrorText, FontSize = 13 };
        error.SetBinding(Label.TextProperty, nameof(viewModel.ErrorMessage));
        var products = new CollectionView { SelectionMode = SelectionMode.Single, ItemTemplate = new DataTemplate(() => ProductRow()) };
        products.SetBinding(ItemsView.ItemsSourceProperty, nameof(viewModel.Products));
        products.SelectionChanged += (_, args) => viewModel.SelectedProduct = args.CurrentSelection.FirstOrDefault() as AgroMG.Domain.DTOs.ProductDto;

        Content = new ScrollView
        {
            Content = new VerticalStackLayout
            {
                Padding = 18,
                Spacing = 12,
                Children =
                {
                    new Label { Text = "Catálogo de productos", FontSize = 24, FontAttributes = FontAttributes.Bold, Style = ThemeStyles.PrimaryText },
                    new Label { Text = "Selecciona un producto para editarlo o desactivarlo.", FontSize = 13, Style = ThemeStyles.SecondaryText },
                    name, presentation, unit, price, error,
                    ActionButton("Guardar producto", viewModel.SaveCommand),
                    ActionButton("Limpiar", viewModel.ClearCommand, true),
                    ActionButton("Desactivar seleccionado", viewModel.DeactivateCommand, true),
                    ActionButton("Actualizar lista", viewModel.LoadCommand, true),
                    products
                }
            }
        };

        Loaded += (_, _) => viewModel.LoadCommand.Execute(null);
    }

    private static View ProductRow() => new Border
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
                CreateBoundLabel("Presentation", false)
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
