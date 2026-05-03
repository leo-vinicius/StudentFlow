using Domain.Exceptions;

namespace Domain.Entities;

public class Anexo
{
    public const int NomeMaxLength = 255;

    public Guid Id { get; private set; }
    public string Nome { get; private set; } = string.Empty;
    public AnexoTipo Tipo { get; private set; }
    public string Referencia { get; private set; } = string.Empty;
    public string? ContentType { get; private set; }
    public long? TamanhoBytes { get; private set; }
    public DateTime DataAnexo { get; private set; }

    private Anexo() { }

    private Anexo(
        Guid id,
        string nome,
        AnexoTipo tipo,
        string referencia,
        string? contentType,
        long? tamanhoBytes)
    {
        Id = id;
        Nome = nome;
        Tipo = tipo;
        Referencia = referencia;
        ContentType = contentType;
        TamanhoBytes = tamanhoBytes;
        DataAnexo = DateTime.UtcNow;
    }

    public static Anexo CriarLink(string nome, string url)
    {
        ValidarNome(nome);

        if (string.IsNullOrWhiteSpace(url))
            throw new DomainException("A URL do link é obrigatória.");

        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
            throw new DomainException("A URL informada não é válida. Utilize http ou https.");

        return new Anexo(Guid.NewGuid(), nome.Trim(), AnexoTipo.Link, url, null, null);
    }

    public static Anexo CriarArquivo(string nome, string referencia, string contentType, long tamanhoBytes)
    {
        ValidarNome(nome);

        if (string.IsNullOrWhiteSpace(referencia))
            throw new DomainException("A referência do arquivo é obrigatória.");

        if (string.IsNullOrWhiteSpace(contentType))
            throw new DomainException("O tipo de conteúdo do arquivo é obrigatório.");

        if (tamanhoBytes <= 0)
            throw new DomainException("O tamanho do arquivo deve ser maior que zero.");

        return new Anexo(Guid.NewGuid(), nome.Trim(), AnexoTipo.Arquivo, referencia, contentType, tamanhoBytes);
    }

    private static void ValidarNome(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new DomainException("O nome do anexo é obrigatório.");

        if (nome.Length > NomeMaxLength)
            throw new DomainException($"O nome do anexo não pode ter mais de {NomeMaxLength} caracteres.");
    }
}
