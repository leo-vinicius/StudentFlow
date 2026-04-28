using System.ComponentModel.DataAnnotations;

namespace Application.Contracts;

public record ReordenarSubAtividadesCommand(
    [Required(ErrorMessage = "A lista de identificadores é obrigatória.")]
    [MinLength(1, ErrorMessage = "A lista deve conter ao menos um identificador.")]
    IList<Guid> IdsNaOrdemDesejada
);
