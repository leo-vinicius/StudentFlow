using Application.Contracts;
using Application.Interfaces;
using Domain.Entities;
using Domain.Repositories;

namespace Application.Services;

public class AtividadeService : IAtividadeService
{
    private readonly IAtividadeRepository _repository;

    public AtividadeService(IAtividadeRepository repository)
    {
        _repository = repository;
    }

    public async Task<AtividadeResponse> CriarAsync(
        CreateAtividadeCommand command,
        Guid usuarioId,
        CancellationToken cancellationToken = default)
    {
        var atividade = Atividade.Criar(
            command.Titulo,
            command.Descricao,
            command.Data,
            command.Hora,
            command.Prioridade,
            usuarioId);

        await _repository.AdicionarAsync(atividade, cancellationToken);

        return MapToResponse(atividade);
    }

    public async Task<AtividadeResponse?> ObterPorIdAsync(
        Guid id,
        Guid usuarioId,
        CancellationToken cancellationToken = default)
    {
        var atividade = await _repository.ObterPorIdAsync(id, usuarioId, cancellationToken);
        return atividade is null ? null : MapToResponse(atividade);
    }

    public async Task<IReadOnlyList<AtividadeResponse>> ListarAsync(
        Guid usuarioId,
        CancellationToken cancellationToken = default)
    {
        var atividades = await _repository.ListarAsync(usuarioId, cancellationToken);
        return atividades.Select(MapToResponse).ToList().AsReadOnly();
    }

    private static AtividadeResponse MapToResponse(Atividade atividade) =>
        new(
            atividade.Id,
            atividade.Titulo,
            atividade.Descricao,
            atividade.Data,
            atividade.Hora,
            atividade.Prioridade.ToString(),
            atividade.DataCriacao,
            atividade.Anexos.Select(a => new AnexoResponse(
                a.Id,
                a.Nome,
                a.Tipo.ToString(),
                a.Referencia,
                a.ContentType,
                a.TamanhoBytes,
                a.DataAnexo)).ToList().AsReadOnly(),
            atividade.SubAtividades
                .OrderBy(s => s.Ordem)
                .Select(s => new SubAtividadeResponse(
                    s.Id,
                    s.Titulo,
                    s.Descricao,
                    s.Status.ToString(),
                    s.Ordem,
                    s.DataCriacao,
                    s.DataConclusao)).ToList().AsReadOnly(),
            atividade.TotalSubAtividades,
            atividade.SubAtividadesConcluidas);
}
