using System.ComponentModel.DataAnnotations;

namespace Application.Contracts;

public record AdicionarLinkCommand(
    [Required(ErrorMessage = "O nome do link é obrigatório.")]
    [MaxLength(255, ErrorMessage = "O nome não pode ter mais de 255 caracteres.")]
    string Nome,

    [Required(ErrorMessage = "A URL é obrigatória.")]
    string Url
);
