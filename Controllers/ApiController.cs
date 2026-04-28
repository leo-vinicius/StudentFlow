using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace StudentFlowAPI.Controllers;

[ApiController]
[Authorize]
public abstract class ApiController : ControllerBase
{
    protected Guid UsuarioId
    {
        get
        {
            var value = User.FindFirstValue(JwtRegisteredClaimNames.Sub);
            return Guid.Parse(value!);
        }
    }
}
