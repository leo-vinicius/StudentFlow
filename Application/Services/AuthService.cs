using Application.Contracts;
using Application.Interfaces;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Repositories;

namespace Application.Services;

public class AuthService : IAuthService
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenService _jwtTokenService;

    public AuthService(
        IUsuarioRepository usuarioRepository,
        IPasswordHasher passwordHasher,
        IJwtTokenService jwtTokenService)
    {
        _usuarioRepository = usuarioRepository;
        _passwordHasher = passwordHasher;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<AuthResponse> RegistrarAsync(
        RegistrarUsuarioCommand command,
        CancellationToken cancellationToken = default)
    {
        if (command.Senha != command.ConfirmarSenha)
            throw new DomainException("A senha e a confirmação de senha não coincidem.");

        var emailJaEmUso = await _usuarioRepository.ExistePorEmailAsync(command.Email, cancellationToken);
        if (emailJaEmUso)
            throw new DomainException("Já existe uma conta com este e-mail.");

        var senhaHash = _passwordHasher.Hash(command.Senha);
        var usuario = Usuario.Criar(command.Nome, command.Email, senhaHash);

        await _usuarioRepository.AdicionarAsync(usuario, cancellationToken);

        return _jwtTokenService.GerarToken(usuario);
    }

    public async Task<AuthResponse> LoginAsync(
        LoginCommand command,
        CancellationToken cancellationToken = default)
    {
        var usuario = await _usuarioRepository.ObterPorEmailAsync(command.Email, cancellationToken);

        // Mensagem genérica intencional: evita enumeração de usuários (user enumeration attack)
        if (usuario is null || !_passwordHasher.Verificar(command.Senha, usuario.SenhaHash))
            throw new DomainException("E-mail ou senha inválidos.");

        return _jwtTokenService.GerarToken(usuario);
    }
}
