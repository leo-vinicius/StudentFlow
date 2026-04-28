using Domain.Entities;
using System.ComponentModel.DataAnnotations;

namespace Application.Contracts;

public record AtualizarSubAtividadeCommand(
    [Required(ErrorMessage = "O título da etapa é obrigatório.")]
    [MaxLength(200, ErrorMessage = "O título da etapa não pode ter mais de 200 caracteres.")]
    string Titulo,

    [MaxLength(1000, ErrorMessage = "A descrição não pode ter mais de 1000 caracteres.")]
    string? Descricao,

    [Required(ErrorMessage = "O status é obrigatório.")]
    [EnumDataType(typeof(StatusSubAtividade), ErrorMessage = "Status inválido. Use: 1 (Pendente), 2 (EmAndamento) ou 3 (Concluida).")]
    StatusSubAtividade Status
);
