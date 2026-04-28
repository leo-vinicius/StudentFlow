namespace Application.Contracts;

public record AnexoResponse(
    Guid Id,
    string Nome,
    string Tipo,
    string Referencia,
    string? ContentType,
    long? TamanhoBytes,
    DateTime DataAnexo
);
