namespace Application.Contracts;

public record SubAtividadeResponse(
    Guid Id,
    string Titulo,
    string? Descricao,
    string Status,
    int Ordem,
    DateTime DataCriacao,
    DateTime? DataConclusao
);
