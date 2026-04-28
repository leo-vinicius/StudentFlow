using System.ComponentModel.DataAnnotations;

namespace Application.Contracts;

public record RegistrarUsuarioCommand(
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [MaxLength(100, ErrorMessage = "O nome não pode ter mais de 100 caracteres.")]
    string Nome,

    [Required(ErrorMessage = "O e-mail é obrigatório.")]
    [EmailAddress(ErrorMessage = "O e-mail informado não é válido.")]
    [MaxLength(254, ErrorMessage = "O e-mail não pode ter mais de 254 caracteres.")]
    string Email,

    [Required(ErrorMessage = "A senha é obrigatória.")]
    [MinLength(8, ErrorMessage = "A senha deve ter no mínimo 8 caracteres.")]
    string Senha,

    [Required(ErrorMessage = "A confirmação de senha é obrigatória.")]
    string ConfirmarSenha
);
