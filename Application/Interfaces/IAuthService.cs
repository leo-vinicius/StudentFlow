using Application.Contracts;

namespace Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponse> RegistrarAsync(RegistrarUsuarioCommand command, CancellationToken cancellationToken = default);
    Task<AuthResponse> LoginAsync(LoginCommand command, CancellationToken cancellationToken = default);
}
