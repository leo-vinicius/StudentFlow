using Application.Contracts;
using Application.Interfaces;
using Domain.Exceptions;
using Domain.Repositories;

namespace Application.Services;

public class LembreteService : ILembreteService
{
    private readonly IAtividadeRepository _repository;

    public LembreteService(IAtividadeRepository repository)
    {
        _repository = repository;
    }

    public async Task<LembreteResponse> AdicionarAsync(
        Guid atividadeId,
        Guid usuarioId,
        int diasAntes,
        CancellationToken cancellationToken = default)
    {
        var atividade = await _repository.ObterPorIdAsync(atividadeId, usuarioId, cancellationToken)
            ?? throw new NotFoundException($"Atividade '{atividadeId}' não encontrada.");

        var lembrete = atividade.AdicionarLembrete(diasAntes);
        await _repository.AtualizarAsync(atividade, cancellationToken);

        return new LembreteResponse(lembrete.Id, lembrete.DiasAntes, lembrete.DataCriacao);
    }

    public async Task<IReadOnlyList<LembreteResponse>> ListarAsync(
        Guid atividadeId,
        Guid usuarioId,
        CancellationToken cancellationToken = default)
    {
        var atividade = await _repository.ObterPorIdAsync(atividadeId, usuarioId, cancellationToken)
            ?? throw new NotFoundException($"Atividade '{atividadeId}' não encontrada.");

        return atividade.Lembretes
            .Select(l => new LembreteResponse(l.Id, l.DiasAntes, l.DataCriacao))
            .ToList()
            .AsReadOnly();
    }

    public async Task RemoverAsync(
        Guid atividadeId,
        Guid usuarioId,
        Guid lembreteId,
        CancellationToken cancellationToken = default)
    {
        var atividade = await _repository.ObterPorIdAsync(atividadeId, usuarioId, cancellationToken)
            ?? throw new NotFoundException($"Atividade '{atividadeId}' não encontrada.");

        atividade.RemoverLembrete(lembreteId);
        await _repository.AtualizarAsync(atividade, cancellationToken);
    }
}
