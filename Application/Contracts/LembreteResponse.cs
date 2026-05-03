namespace Application.Contracts;

public record LembreteResponse(
    Guid Id,
    int DiasAntes,
    DateTime DataCriacao
);
