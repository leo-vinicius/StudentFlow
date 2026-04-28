using Application.Contracts;

namespace Application.Interfaces;

public interface IAnexoService
{
    Task<AnexoResponse> AdicionarLinkAsync(Guid atividadeId, Guid usuarioId, AdicionarLinkCommand command, CancellationToken cancellationToken = default);
    Task<AnexoResponse> AdicionarArquivoAsync(Guid atividadeId, Guid usuarioId, string nome, string contentType, long tamanhoBytes, Stream conteudo, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AnexoResponse>> ListarAsync(Guid atividadeId, Guid usuarioId, CancellationToken cancellationToken = default);
    Task RemoverAsync(Guid atividadeId, Guid usuarioId, Guid anexoId, CancellationToken cancellationToken = default);
    Task<ArquivoDownloadResult> BaixarArquivoAsync(Guid atividadeId, Guid usuarioId, Guid anexoId, CancellationToken cancellationToken = default);
}
