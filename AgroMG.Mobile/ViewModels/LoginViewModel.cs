using AgroMG.Mobile.Services;

namespace AgroMG.Mobile.ViewModels;

public sealed class LoginViewModel : ViewModelBase
{
    private readonly IAuthenticationService _authenticationService;
    private readonly IAppNavigationService _navigationService;
    private string _email = string.Empty;
    private string _password = string.Empty;
    private string _errorMessage = string.Empty;
    private bool _isBusy;

    public LoginViewModel(IAuthenticationService authenticationService, IAppNavigationService navigationService)
    {
        _authenticationService = authenticationService;
        _navigationService = navigationService;
        LoginCommand = new AsyncCommand(SignInAsync, () => !IsBusy && !string.IsNullOrWhiteSpace(Email) && !string.IsNullOrWhiteSpace(Password));
    }

    public AsyncCommand LoginCommand { get; }
    public string Email { get => _email; set { if (SetProperty(ref _email, value)) LoginCommand.NotifyCanExecuteChanged(); } }
    public string Password { get => _password; set { if (SetProperty(ref _password, value)) LoginCommand.NotifyCanExecuteChanged(); } }
    public string ErrorMessage { get => _errorMessage; private set => SetProperty(ref _errorMessage, value); }
    public bool IsBusy { get => _isBusy; private set { if (SetProperty(ref _isBusy, value)) LoginCommand.NotifyCanExecuteChanged(); } }

    private async Task SignInAsync()
    {
        IsBusy = true;
        ErrorMessage = string.Empty;
        try
        {
            await _authenticationService.SignInAsync(Email.Trim(), Password);
            await _navigationService.ShowAuthenticatedAreaAsync();
        }
        catch (Exception exception)
        {
            ErrorMessage = exception.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }
}
