using Application.Contracts;
using Application.Interfaces;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Repositories;

namespace Application.Services;

public class SubAtividadeService : ISubAtividadeService
{
    private readonly IAtividadeRepository _atividadeRepository;

    public SubAtividadeService(IAtividadeRepository atividadeRepository)
    {
        _atividadeRepository = atividadeRepository;
    }

    public async Task<SubAtividadeResponse> AdicionarAsync(
        Guid atividadeId,
        Guid usuarioId,
        AdicionarSubAtividadeCommand command,
        CancellationToken cancellationToken = default)
    {
        var atividade = await ObterAtividadeOuLancarAsync(atividadeId, usuarioId, cancellationToken);

        var sub = atividade.AdicionarSubAtividade(command.Titulo, command.Descricao);

        await _atividadeRepository.AtualizarAsync(atividade, cancellationToken);

        return MapToResponse(sub);
    }

    public async Task<IReadOnlyList<SubAtividadeResponse>> ListarAsync(
        Guid atividadeId,
        Guid usuarioId,
        CancellationToken cancellationToken = default)
    {
        var atividade = await ObterAtividadeOuLancarAsync(atividadeId, usuarioId, cancellationToken);

        return atividade.SubAtividades
            .OrderBy(s => s.Ordem)
            .Select(MapToResponse)
            .ToList()
            .AsReadOnly();
    }

    public async Task<SubAtividadeResponse> AtualizarAsync(
        Guid atividadeId,
        Guid usuarioId,
        Guid subAtividadeId,
        AtualizarSubAtividadeCommand command,
        CancellationToken cancellationToken = default)
    {
        var atividade = await ObterAtividadeOuLancarAsync(atividadeId, usuarioId, cancellationToken);

        atividade.AtualizarSubAtividade(subAtividadeId, command.Titulo, command.Descricao, command.Status);

        await _atividadeRepository.AtualizarAsync(atividade, cancellationToken);

        var sub = atividade.ObterSubAtividade(subAtividadeId);
        return MapToResponse(sub);
    }

    public async Task RemoverAsync(
        Guid atividadeId,
        Guid usuarioId,
        Guid subAtividadeId,
        CancellationToken cancellationToken = default)
    {
        var atividade = await ObterAtividadeOuLancarAsync(atividadeId, usuarioId, cancellationToken);

        atividade.RemoverSubAtividade(subAtividadeId);

        await _atividadeRepository.AtualizarAsync(atividade, cancellationToken);
    }

    public async Task ReordenarAsync(
        Guid atividadeId,
        Guid usuarioId,
        ReordenarSubAtividadesCommand command,
        CancellationToken cancellationToken = default)
    {
        var atividade = await ObterAtividadeOuLancarAsync(atividadeId, usuarioId, cancellationToken);

        atividade.ReordenarSubAtividades(command.IdsNaOrdemDesejada);

        await _atividadeRepository.AtualizarAsync(atividade, cancellationToken);
    }

    private async Task<Atividade> ObterAtividadeOuLancarAsync(
        Guid atividadeId,
        Guid usuarioId,
        CancellationToken cancellationToken)
    {
        return await _atividadeRepository.ObterPorIdAsync(atividadeId, usuarioId, cancellationToken)
            ?? throw new NotFoundException($"Atividade '{atividadeId}' não encontrada.");
    }

    private static SubAtividadeResponse MapToResponse(SubAtividade sub) =>
        new(sub.Id, sub.Titulo, sub.Descricao, sub.Status.ToString(), sub.Ordem, sub.DataCriacao, sub.DataConclusao);
}
