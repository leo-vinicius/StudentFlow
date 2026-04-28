namespace Application.Contracts;

public record AuthResponse(
    string Token,
    DateTime Expiracao,
    UsuarioResponse Usuario
);
