using Application.Contracts;

namespace Application.Interfaces;

public interface IAtividadeService
{
    Task<AtividadeResponse> CriarAsync(CreateAtividadeCommand command, Guid usuarioId, CancellationToken cancellationToken = default);
    Task<AtividadeResponse?> ObterPorIdAsync(Guid id, Guid usuarioId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AtividadeResponse>> ListarAsync(Guid usuarioId, CancellationToken cancellationToken = default);
}
