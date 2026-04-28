using Application.Contracts;
using Domain.Entities;

namespace Application.Interfaces;

public interface IJwtTokenService
{
    AuthResponse GerarToken(Usuario usuario);
}
