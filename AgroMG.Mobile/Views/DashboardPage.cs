using AgroMG.Mobile.ViewModels;

namespace AgroMG.Mobile.Views;

public sealed class DashboardPage : ContentPage
{
    public DashboardPage(DashboardViewModel viewModel)
    {
        BindingContext = viewModel;
        Title = "Inicio";

        var title = new Label { FontSize = 28, FontAttributes = FontAttributes.Bold, Style = ThemeStyles.PrimaryText };
        title.SetBinding(Label.TextProperty, nameof(viewModel.Title));
        var subtitle = new Label { FontSize = 15, Style = ThemeStyles.SecondaryText };
        subtitle.SetBinding(Label.TextProperty, nameof(viewModel.Subtitle));
        var notice = new Label { FontSize = 14, Style = ThemeStyles.SecondaryText, LineBreakMode = LineBreakMode.WordWrap };
        notice.SetBinding(Label.TextProperty, nameof(viewModel.ConnectionNotice));

        Content = new ScrollView
        {
            Content = new VerticalStackLayout
            {
                Padding = new Thickness(22, 30),
                Spacing = 16,
                Children =
                {
                    new Label { Text = "AGROINSUMOS MG", FontSize = 12, FontAttributes = FontAttributes.Bold, Style = ThemeStyles.AccentText },
                    title,
                    subtitle,
                    new Border
                    {
                        StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = 16 },
                        Padding = 18,
                        Margin = new Thickness(0, 16),
                        Content = notice
                    },
                    ConnectionButton(viewModel),
                    new Label { Text = "Acceso rápido", FontSize = 18, FontAttributes = FontAttributes.Bold, Style = ThemeStyles.PrimaryText, Margin = new Thickness(0, 12, 0, 0) },
                    new Label { Text = "Usa la navegación inferior para abrir clientes, productos, notas, abonos y reportes.", FontSize = 14, Style = ThemeStyles.SecondaryText, LineBreakMode = LineBreakMode.WordWrap }
                }
            }
        };
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        ((DashboardViewModel)BindingContext).CheckConnectionCommand.Execute(null);
    }

    private static Button ConnectionButton(DashboardViewModel viewModel)
    {
        var button = new Button { Text = "Comprobar conexión", Style = ThemeStyles.SecondaryActionButton };
        button.SetBinding(Button.CommandProperty, nameof(viewModel.CheckConnectionCommand));
        return button;
    }
}
