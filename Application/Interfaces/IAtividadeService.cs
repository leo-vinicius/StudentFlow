using Application.Contracts;
using Domain.Queries;

namespace Application.Interfaces;

public interface IAtividadeService
{
    Task<AtividadeResponse> CriarAsync(CreateAtividadeCommand command, Guid usuarioId, CancellationToken cancellationToken = default);
    Task<AtividadeResponse?> ObterPorIdAsync(Guid id, Guid usuarioId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AtividadeResponse>> ListarAsync(Guid usuarioId, FiltroAtividadeQuery? filtro = null, CancellationToken cancellationToken = default);
    Task<AtividadeResponse> AlterarStatusAsync(Guid id, Guid usuarioId, AlterarStatusAtividadeCommand command, CancellationToken cancellationToken = default);
    Task<VisaoSemanalResponse> ListarSemanalAsync(Guid usuarioId, int ano, int semana, CancellationToken cancellationToken = default);
    Task<VisaoMensalResponse> ListarMensalAsync(Guid usuarioId, int ano, int mes, CancellationToken cancellationToken = default);
}
