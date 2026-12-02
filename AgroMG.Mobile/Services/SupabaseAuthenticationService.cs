using System.Net.Http.Json;
using System.Text.Json.Serialization;
using AgroMG.Mobile.Configuration;

namespace AgroMG.Mobile.Services;

public sealed class SupabaseAuthenticationService(
    HttpClient httpClient,
    MobileServiceSettings settings,
    IUserSessionStore sessionStore) : IAuthenticationService
{
    public async Task SignInAsync(string email, string password, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(settings.SupabaseUrl) || string.IsNullOrWhiteSpace(settings.SupabaseAnonKey))
        {
            throw new InvalidOperationException("Configura AGROMG_SUPABASE_URL y AGROMG_SUPABASE_ANON_KEY antes de iniciar sesión.");
        }

        var endpoint = new Uri(settings.GetSupabaseBaseUri(), "auth/v1/token?grant_type=password");
        using var request = new HttpRequestMessage(HttpMethod.Post, endpoint);
        request.Headers.Add("apikey", settings.SupabaseAnonKey);
        request.Content = JsonContent.Create(new { email, password });

        using var response = await httpClient.SendAsync(request, cancellationToken);
        var session = await response.Content.ReadFromJsonAsync<SupabaseSession>(cancellationToken: cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException(session?.Message ?? "No fue posible iniciar sesión con Supabase.", null, response.StatusCode);
        }

        if (session is null || string.IsNullOrWhiteSpace(session.AccessToken) || string.IsNullOrWhiteSpace(session.User?.Id))
        {
            throw new InvalidOperationException("Supabase respondió sin una sesión de usuario válida.");
        }

        await sessionStore.SaveAsync(session.AccessToken, session.RefreshToken ?? string.Empty, session.User.Id);
    }

    private sealed record SupabaseSession(
        [property: JsonPropertyName("access_token")] string? AccessToken,
        [property: JsonPropertyName("refresh_token")] string? RefreshToken,
        [property: JsonPropertyName("user")] SupabaseUser? User,
        [property: JsonPropertyName("msg")] string? Message);

    private sealed record SupabaseUser([property: JsonPropertyName("id")] string? Id);
}
