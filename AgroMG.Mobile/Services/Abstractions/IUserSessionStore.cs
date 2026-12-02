namespace AgroMG.Mobile.Services;

public interface IUserSessionStore
{
    Task SaveAsync(string accessToken, string refreshToken, string userId);
    Task<string?> GetAccessTokenAsync();
}
