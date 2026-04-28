namespace Application.Contracts;

public record UsuarioResponse(
    Guid Id,
    string Nome,
    string Email
);
