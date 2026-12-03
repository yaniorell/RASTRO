using Rastro.API.Modules.Citizens.DTOs;

namespace Rastro.API.Modules.Citizens.Services;

public interface ICitizenProfileService
{
    Task<PerfilCiudadanoDto> GetOwnProfileAsync(int userId, CancellationToken cancellationToken = default);
    Task<PerfilCiudadanoDto> UpsertOwnProfileAsync(int userId, ActualizarPerfilCiudadanoRequest request, CancellationToken cancellationToken = default);
}
