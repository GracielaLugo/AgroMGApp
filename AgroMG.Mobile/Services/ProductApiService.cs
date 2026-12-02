using System.Net.Http.Json;
using AgroMG.Domain.DTOs;
using AgroMG.Mobile.Configuration;

namespace AgroMG.Mobile.Services;

public sealed class ProductApiService(HttpClient httpClient, MobileServiceSettings settings) : IProductService
{
    public async Task<IReadOnlyList<ProductDto>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await httpClient.GetFromJsonAsync<List<ProductDto>>(Endpoint(), cancellationToken) ?? [];

    public async Task<ProductDto> CreateAsync(SaveProductRequest request, CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PostAsJsonAsync(Endpoint(), request, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<ProductDto>(cancellationToken: cancellationToken)
            ?? throw new InvalidOperationException("La API respondió sin el producto creado.");
    }

    public async Task<ProductDto> UpdateAsync(Guid id, SaveProductRequest request, CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PutAsJsonAsync($"{Endpoint()}/{id}", request, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<ProductDto>(cancellationToken: cancellationToken)
            ?? throw new InvalidOperationException("La API respondió sin el producto actualizado.");
    }

    public async Task DeactivateAsync(Guid id, CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.DeleteAsync($"{Endpoint()}/{id}", cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    private string Endpoint() => new Uri(settings.GetApiBaseUri(), "api/products").ToString();
}
