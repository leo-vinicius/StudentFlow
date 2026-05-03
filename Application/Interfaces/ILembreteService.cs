using Application.Contracts;

namespace Application.Interfaces;

public interface ILembreteService
{
    Task<LembreteResponse> AdicionarAsync(Guid atividadeId, Guid usuarioId, int diasAntes, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<LembreteResponse>> ListarAsync(Guid atividadeId, Guid usuarioId, CancellationToken cancellationToken = default);
    Task RemoverAsync(Guid atividadeId, Guid usuarioId, Guid lembreteId, CancellationToken cancellationToken = default);
}
