namespace AgroMG.Mobile.Services;

public sealed class SecureUserSessionStore : IUserSessionStore
{
    private const string AccessTokenKey = "agromg_access_token";
    private const string RefreshTokenKey = "agromg_refresh_token";
    private const string UserIdKey = "agromg_user_id";

    public Task SaveAsync(string accessToken, string refreshToken, string userId) => Task.WhenAll(
        SecureStorage.Default.SetAsync(AccessTokenKey, accessToken),
        SecureStorage.Default.SetAsync(RefreshTokenKey, refreshToken),
        SecureStorage.Default.SetAsync(UserIdKey, userId));

    public Task<string?> GetAccessTokenAsync() => SecureStorage.Default.GetAsync(AccessTokenKey);
}
