using AgroMG.Domain.DTOs;

namespace AgroMG.Mobile.Services;

public interface IClientService
{
    Task<IReadOnlyList<ClientDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<ClientDto> CreateAsync(SaveClientRequest request, CancellationToken cancellationToken = default);
    Task<ClientDto> UpdateAsync(Guid id, SaveClientRequest request, CancellationToken cancellationToken = default);
    Task DeactivateAsync(Guid id, CancellationToken cancellationToken = default);
}
