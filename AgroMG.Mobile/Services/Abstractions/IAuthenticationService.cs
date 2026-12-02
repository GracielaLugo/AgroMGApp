namespace AgroMG.Mobile.Services;

public interface IAuthenticationService
{
    Task SignInAsync(string email, string password, CancellationToken cancellationToken = default);
}
