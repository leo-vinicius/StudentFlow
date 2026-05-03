using Domain.Entities;
using Domain.Queries;

namespace Domain.Repositories;

public interface IAtividadeRepository
{
    Task AdicionarAsync(Atividade atividade, CancellationToken cancellationToken = default);
    Task AtualizarAsync(Atividade atividade, CancellationToken cancellationToken = default);
    Task<Atividade?> ObterPorIdAsync(Guid id, Guid usuarioId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Atividade>> ListarAsync(Guid usuarioId, FiltroAtividadeQuery? filtro = null, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Atividade>> ListarPorPeriodoAsync(Guid usuarioId, DateOnly dataInicio, DateOnly dataFim, CancellationToken cancellationToken = default);
}
