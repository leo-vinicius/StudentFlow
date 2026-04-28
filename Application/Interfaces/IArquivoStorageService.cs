namespace Application.Interfaces;

public interface IArquivoStorageService
{
    Task<string> SalvarAsync(Stream conteudo, string nomeArquivo, CancellationToken cancellationToken = default);
    Task<Stream> LerAsync(string referencia, CancellationToken cancellationToken = default);
    Task RemoverAsync(string referencia, CancellationToken cancellationToken = default);
}
