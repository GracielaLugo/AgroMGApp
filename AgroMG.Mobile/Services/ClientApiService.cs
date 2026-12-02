using System.Net.Http.Json;
using AgroMG.Domain.DTOs;
using AgroMG.Mobile.Configuration;

namespace AgroMG.Mobile.Services;

public sealed class ClientApiService(HttpClient httpClient, MobileServiceSettings settings) : IClientService
{
    public async Task<IReadOnlyList<ClientDto>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await httpClient.GetFromJsonAsync<List<ClientDto>>(Endpoint(), cancellationToken) ?? [];

    public async Task<ClientDto> CreateAsync(SaveClientRequest request, CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PostAsJsonAsync(Endpoint(), request, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<ClientDto>(cancellationToken: cancellationToken)
            ?? throw new InvalidOperationException("La API respondió sin el cliente creado.");
    }

    public async Task<ClientDto> UpdateAsync(Guid id, SaveClientRequest request, CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PutAsJsonAsync($"{Endpoint()}/{id}", request, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<ClientDto>(cancellationToken: cancellationToken)
            ?? throw new InvalidOperationException("La API respondió sin el cliente actualizado.");
    }

    public async Task DeactivateAsync(Guid id, CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.DeleteAsync($"{Endpoint()}/{id}", cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    private string Endpoint() => new Uri(settings.GetApiBaseUri(), "api/clients").ToString();
}
