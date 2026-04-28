using Application.Contracts;
using Application.Interfaces;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Repositories;

namespace Application.Services;

public class AnexoService : IAnexoService
{
    private const long TamanhoMaximoBytes = 50 * 1024 * 1024; // 50 MB

    private static readonly HashSet<string> ExtensõesPermitidas =
    [
        ".pdf", ".doc", ".docx", ".ppt", ".pptx",
        ".xls", ".xlsx", ".png", ".jpg", ".jpeg",
        ".gif", ".zip", ".txt", ".md"
    ];

    private readonly IAtividadeRepository _atividadeRepository;
    private readonly IArquivoStorageService _storageService;

    public AnexoService(IAtividadeRepository atividadeRepository, IArquivoStorageService storageService)
    {
        _atividadeRepository = atividadeRepository;
        _storageService = storageService;
    }

    public async Task<AnexoResponse> AdicionarLinkAsync(
        Guid atividadeId,
        Guid usuarioId,
        AdicionarLinkCommand command,
        CancellationToken cancellationToken = default)
    {
        var atividade = await ObterAtividadeOuLancarAsync(atividadeId, usuarioId, cancellationToken);

        var anexo = Anexo.CriarLink(command.Nome, command.Url);
        atividade.AdicionarAnexo(anexo);

        await _atividadeRepository.AtualizarAsync(atividade, cancellationToken);

        return MapToResponse(anexo);
    }

    public async Task<AnexoResponse> AdicionarArquivoAsync(
        Guid atividadeId,
        Guid usuarioId,
        string nome,
        string contentType,
        long tamanhoBytes,
        Stream conteudo,
        CancellationToken cancellationToken = default)
    {
        ValidarArquivo(nome, tamanhoBytes);

        var atividade = await ObterAtividadeOuLancarAsync(atividadeId, usuarioId, cancellationToken);

        var referencia = await _storageService.SalvarAsync(conteudo, nome, cancellationToken);
        var anexo = Anexo.CriarArquivo(nome, referencia, contentType, tamanhoBytes);
        atividade.AdicionarAnexo(anexo);

        await _atividadeRepository.AtualizarAsync(atividade, cancellationToken);

        return MapToResponse(anexo);
    }

    public async Task<IReadOnlyList<AnexoResponse>> ListarAsync(
        Guid atividadeId,
        Guid usuarioId,
        CancellationToken cancellationToken = default)
    {
        var atividade = await ObterAtividadeOuLancarAsync(atividadeId, usuarioId, cancellationToken);
        return atividade.Anexos.Select(MapToResponse).ToList().AsReadOnly();
    }

    public async Task RemoverAsync(
        Guid atividadeId,
        Guid usuarioId,
        Guid anexoId,
        CancellationToken cancellationToken = default)
    {
        var atividade = await ObterAtividadeOuLancarAsync(atividadeId, usuarioId, cancellationToken);

        var anexo = atividade.ObterAnexo(anexoId);

        if (anexo.Tipo == AnexoTipo.Arquivo)
            await _storageService.RemoverAsync(anexo.Referencia, cancellationToken);

        atividade.RemoverAnexo(anexoId);

        await _atividadeRepository.AtualizarAsync(atividade, cancellationToken);
    }

    public async Task<ArquivoDownloadResult> BaixarArquivoAsync(
        Guid atividadeId,
        Guid usuarioId,
        Guid anexoId,
        CancellationToken cancellationToken = default)
    {
        var atividade = await ObterAtividadeOuLancarAsync(atividadeId, usuarioId, cancellationToken);
        var anexo = atividade.ObterAnexo(anexoId);

        if (anexo.Tipo != AnexoTipo.Arquivo)
            throw new DomainException("Somente anexos do tipo arquivo podem ser baixados.");

        var stream = await _storageService.LerAsync(anexo.Referencia, cancellationToken);

        return new ArquivoDownloadResult(stream, anexo.ContentType!, anexo.Nome);
    }

    private async Task<Atividade> ObterAtividadeOuLancarAsync(
        Guid atividadeId,
        Guid usuarioId,
        CancellationToken cancellationToken)
    {
        return await _atividadeRepository.ObterPorIdAsync(atividadeId, usuarioId, cancellationToken)
            ?? throw new NotFoundException($"Atividade '{atividadeId}' não encontrada.");
    }

    private static void ValidarArquivo(string nome, long tamanhoBytes)
    {
        if (tamanhoBytes > TamanhoMaximoBytes)
            throw new DomainException($"O arquivo excede o tamanho máximo permitido de {TamanhoMaximoBytes / 1024 / 1024} MB.");

        var extensao = Path.GetExtension(nome).ToLowerInvariant();
        if (!ExtensõesPermitidas.Contains(extensao))
            throw new DomainException($"Extensão '{extensao}' não permitida. Extensões aceitas: {string.Join(", ", ExtensõesPermitidas)}.");
    }

    private static AnexoResponse MapToResponse(Anexo anexo) =>
        new(
            anexo.Id,
            anexo.Nome,
            anexo.Tipo.ToString(),
            anexo.Referencia,
            anexo.ContentType,
            anexo.TamanhoBytes,
            anexo.DataAnexo);
}
