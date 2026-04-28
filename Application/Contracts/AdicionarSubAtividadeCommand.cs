using System.ComponentModel.DataAnnotations;

namespace Application.Contracts;

public record AdicionarSubAtividadeCommand(
    [Required(ErrorMessage = "O título da etapa é obrigatório.")]
    [MaxLength(200, ErrorMessage = "O título da etapa não pode ter mais de 200 caracteres.")]
    string Titulo,

    [MaxLength(1000, ErrorMessage = "A descrição não pode ter mais de 1000 caracteres.")]
    string? Descricao
);
