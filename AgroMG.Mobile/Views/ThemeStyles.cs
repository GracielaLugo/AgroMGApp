namespace AgroMG.Mobile.Views;

internal static class ThemeStyles
{
    public static Style PrimaryText => Get("PrimaryTextLabel");
    public static Style SecondaryText => Get("SecondaryTextLabel");
    public static Style AccentText => Get("AccentTextLabel");
    public static Style ErrorText => Get("ErrorTextLabel");
    public static Style PrimaryActionButton => Get("PrimaryActionButton");
    public static Style SecondaryActionButton => Get("SecondaryActionButton");

    private static Style Get(string key)
    {
        var application = Application.Current
            ?? throw new InvalidOperationException("La aplicación MAUI aún no está inicializada.");
        return (Style)application.Resources[key];
    }
}
