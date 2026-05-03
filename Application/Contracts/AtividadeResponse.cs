namespace Application.Contracts;

public record AtividadeResponse(
    Guid Id,
    string Titulo,
    string Descricao,
    DateOnly Data,
    TimeOnly Hora,
    string Prioridade,
    string Status,
    DateTime DataCriacao,
    DateTime? DataConclusao,
    IReadOnlyList<AnexoResponse> Anexos,
    IReadOnlyList<SubAtividadeResponse> SubAtividades,
    IReadOnlyList<LembreteResponse> Lembretes,
    int TotalSubAtividades,
    int SubAtividadesConcluidas
);
