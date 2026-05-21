using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Reddish.Application.Common.Exceptions;

namespace Reddish.Api.Controllers;

[ApiController]
public abstract class BaseApiController : ControllerBase
{
    protected Guid UserId
    {
        get
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier)
                        ?? User.FindFirst(JwtRegisteredClaimNames.Sub)
                        ?? throw new UnauthorizedException("UserId not found");

            return Guid.Parse(claim.Value);
        }
    }
}