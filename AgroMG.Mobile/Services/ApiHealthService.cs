using AgroMG.Mobile.Configuration;

namespace AgroMG.Mobile.Services;

public sealed class ApiHealthService(HttpClient httpClient, MobileServiceSettings settings)
{
    public async Task<bool> IsDatabaseConnectedAsync(CancellationToken cancellationToken = default)
    {
        var endpoint = new Uri(settings.GetApiBaseUri(), "health/database");
        using var response = await httpClient.GetAsync(endpoint, cancellationToken);
        if (response.StatusCode == System.Net.HttpStatusCode.ServiceUnavailable)
        {
            return false;
        }

        response.EnsureSuccessStatusCode();
        return true;
    }
}
