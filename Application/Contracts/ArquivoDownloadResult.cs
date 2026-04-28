namespace Application.Contracts;

public record ArquivoDownloadResult(
    Stream Conteudo,
    string ContentType,
    string NomeArquivo
);
