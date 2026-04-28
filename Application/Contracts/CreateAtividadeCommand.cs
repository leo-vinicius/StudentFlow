using Domain.Entities;
using System.ComponentModel.DataAnnotations;

namespace Application.Contracts;

public record CreateAtividadeCommand(
    [Required(ErrorMessage = "O título é obrigatório.")]
    [MaxLength(150, ErrorMessage = "O título não pode ter mais de 150 caracteres.")]
    string Titulo,

    [Required(ErrorMessage = "A descrição é obrigatória.")]
    [MaxLength(1000, ErrorMessage = "A descrição não pode ter mais de 1000 caracteres.")]
    string Descricao,

    [Required(ErrorMessage = "A data é obrigatória.")]
    DateOnly Data,

    [Required(ErrorMessage = "O horário é obrigatório.")]
    TimeOnly Hora,

    [Required(ErrorMessage = "A prioridade é obrigatória.")]
    [EnumDataType(typeof(PrioridadeAtividade), ErrorMessage = "Prioridade inválida. Use: 1 (Baixa), 2 (Media) ou 3 (Alta).")]
    PrioridadeAtividade Prioridade
);
