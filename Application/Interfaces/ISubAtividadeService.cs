using Application.Contracts;

namespace Application.Interfaces;

public interface ISubAtividadeService
{
    Task<SubAtividadeResponse> AdicionarAsync(Guid atividadeId, Guid usuarioId, AdicionarSubAtividadeCommand command, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<SubAtividadeResponse>> ListarAsync(Guid atividadeId, Guid usuarioId, CancellationToken cancellationToken = default);
    Task<SubAtividadeResponse> AtualizarAsync(Guid atividadeId, Guid usuarioId, Guid subAtividadeId, AtualizarSubAtividadeCommand command, CancellationToken cancellationToken = default);
    Task RemoverAsync(Guid atividadeId, Guid usuarioId, Guid subAtividadeId, CancellationToken cancellationToken = default);
    Task ReordenarAsync(Guid atividadeId, Guid usuarioId, ReordenarSubAtividadesCommand command, CancellationToken cancellationToken = default);
}
