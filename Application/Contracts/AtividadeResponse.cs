namespace Application.Contracts;

public record AtividadeResponse(
    Guid Id,
    string Titulo,
    string Descricao,
    DateOnly Data,
    TimeOnly Hora,
    string Prioridade,
    DateTime DataCriacao,
    IReadOnlyList<AnexoResponse> Anexos,
    IReadOnlyList<SubAtividadeResponse> SubAtividades,
    int TotalSubAtividades,
    int SubAtividadesConcluidas
);
