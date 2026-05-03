using System.ComponentModel.DataAnnotations;

namespace Application.Contracts;

public record AdicionarLembreteCommand(
    [Range(1, 365)] int DiasAntes
);
