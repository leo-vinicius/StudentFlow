using System.Globalization;
using Application.Contracts;
using Application.Interfaces;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Queries;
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
        FiltroAtividadeQuery? filtro = null,
        CancellationToken cancellationToken = default)
    {
        var atividades = await _repository.ListarAsync(usuarioId, filtro, cancellationToken);
        return atividades.Select(MapToResponse).ToList().AsReadOnly();
    }

    public async Task<AtividadeResponse> AlterarStatusAsync(
        Guid id,
        Guid usuarioId,
        AlterarStatusAtividadeCommand command,
        CancellationToken cancellationToken = default)
    {
        var atividade = await _repository.ObterPorIdAsync(id, usuarioId, cancellationToken)
            ?? throw new NotFoundException($"Atividade '{id}' não encontrada.");

        switch (command.NovoStatus)
        {
            case StatusAtividade.EmAndamento:
                atividade.IniciarProgresso();
                break;
            case StatusAtividade.Concluida:
                atividade.Concluir();
                break;
            case StatusAtividade.Pendente:
                atividade.Reabrir();
                break;
            default:
                throw new DomainException("Status inválido.");
        }

        await _repository.AtualizarAsync(atividade, cancellationToken);
        return MapToResponse(atividade);
    }

    public async Task<VisaoSemanalResponse> ListarSemanalAsync(
        Guid usuarioId,
        int ano,
        int semana,
        CancellationToken cancellationToken = default)
    {
        var (inicio, fim) = ObterInicioFimSemana(ano, semana);

        var atividades = await _repository.ListarPorPeriodoAsync(usuarioId, inicio, fim, cancellationToken);

        var dias = Enumerable.Range(0, 7)
            .Select(d => inicio.AddDays(d))
            .Select(data => new DiaAtividades(
                data,
                atividades
                    .Where(a => a.Data == data)
                    .OrderBy(a => a.Hora)
                    .Select(MapToResponse)
                    .ToList()
                    .AsReadOnly()))
            .ToList()
            .AsReadOnly();

        return new VisaoSemanalResponse(ano, semana, inicio, fim, dias);
    }

    public async Task<VisaoMensalResponse> ListarMensalAsync(
        Guid usuarioId,
        int ano,
        int mes,
        CancellationToken cancellationToken = default)
    {
        var inicio = new DateOnly(ano, mes, 1);
        var fim = inicio.AddMonths(1).AddDays(-1);

        var atividades = await _repository.ListarPorPeriodoAsync(usuarioId, inicio, fim, cancellationToken);

        var dias = Enumerable.Range(0, fim.Day)
            .Select(d => inicio.AddDays(d))
            .Select(data => new DiaAtividades(
                data,
                atividades
                    .Where(a => a.Data == data)
                    .OrderBy(a => a.Hora)
                    .Select(MapToResponse)
                    .ToList()
                    .AsReadOnly()))
            .ToList()
            .AsReadOnly();

        return new VisaoMensalResponse(ano, mes, dias);
    }

    private static (DateOnly Inicio, DateOnly Fim) ObterInicioFimSemana(int ano, int semana)
    {
        // ISOWeek.ToDateTime returns the date of the given weekday in the ISO week
        var inicioDate = ISOWeek.ToDateTime(ano, semana, DayOfWeek.Monday);
        var inicio = DateOnly.FromDateTime(inicioDate);
        return (inicio, inicio.AddDays(6));
    }

    internal static AtividadeResponse MapToResponse(Atividade atividade) =>
        new(
            atividade.Id,
            atividade.Titulo,
            atividade.Descricao,
            atividade.Data,
            atividade.Hora,
            atividade.Prioridade.ToString(),
            atividade.Status.ToString(),
            atividade.DataCriacao,
            atividade.DataConclusao,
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
            atividade.Lembretes
                .Select(l => new LembreteResponse(l.Id, l.DiasAntes, l.DataCriacao))
                .ToList()
                .AsReadOnly(),
            atividade.TotalSubAtividades,
            atividade.SubAtividadesConcluidas);
}
