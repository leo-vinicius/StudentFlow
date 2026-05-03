namespace Application.Contracts;

public record DiaAtividades(
    DateOnly Data,
    IReadOnlyList<AtividadeResponse> Atividades
);

public record VisaoSemanalResponse(
    int Ano,
    int Semana,
    DateOnly Inicio,
    DateOnly Fim,
    IReadOnlyList<DiaAtividades> Dias
);

public record VisaoMensalResponse(
    int Ano,
    int Mes,
    IReadOnlyList<DiaAtividades> Dias
);
