using AgroMG.Mobile.ViewModels;

namespace AgroMG.Mobile.Views;

public sealed class LoginPage : ContentPage
{
    public LoginPage(LoginViewModel viewModel)
    {
        BindingContext = viewModel;
        Title = "Iniciar sesión";

        var email = new Entry { Placeholder = "Correo electrónico", Keyboard = Keyboard.Email, ReturnType = ReturnType.Next };
        email.SetBinding(Entry.TextProperty, nameof(viewModel.Email));
        var password = new Entry { Placeholder = "Contraseña", IsPassword = true, ReturnType = ReturnType.Go };
        password.SetBinding(Entry.TextProperty, nameof(viewModel.Password));
        var error = new Label { Style = ThemeStyles.ErrorText, FontSize = 13 };
        error.SetBinding(Label.TextProperty, nameof(viewModel.ErrorMessage));
        var login = new Button { Text = "Iniciar sesión", Style = ThemeStyles.PrimaryActionButton, HeightRequest = 54, CornerRadius = 12 };
        login.SetBinding(Button.CommandProperty, nameof(viewModel.LoginCommand));

        Content = new Grid
        {
            Padding = new Thickness(28),
            Children =
            {
                new VerticalStackLayout
                {
                    Spacing = 18,
                    VerticalOptions = LayoutOptions.Center,
                    Children =
                    {
                        new Label { Text = "AGROMG", FontSize = 16, FontAttributes = FontAttributes.Bold, Style = ThemeStyles.AccentText, HorizontalTextAlignment = TextAlignment.Center },
                        new Label { Text = "Control", FontSize = 36, FontAttributes = FontAttributes.Bold, Style = ThemeStyles.PrimaryText, HorizontalTextAlignment = TextAlignment.Center },
                        new Label { Text = "Gestión de remisiones y clientes", FontSize = 15, Style = ThemeStyles.SecondaryText, HorizontalTextAlignment = TextAlignment.Center, Margin = new Thickness(0, 0, 0, 20) },
                        email,
                        password,
                        error,
                        login
                    }
                }
            }
        };
    }
}
