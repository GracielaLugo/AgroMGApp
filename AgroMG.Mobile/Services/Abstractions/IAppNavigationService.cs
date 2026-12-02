namespace AgroMG.Mobile.Services;

public interface IAppNavigationService
{
    Task ShowAuthenticatedAreaAsync();
    Task NavigateToAsync(string route);
}
