using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using pruebatecnica.nubelity.Models;
using pruebatecnica.nubelity.Models.Dtos;
using pruebatecnica.nubelity.Repositories;
using pruebatecnica.nubelity.Services;

namespace pruebatecnica.nubelity.Controllers;

[ApiController]
[Route("login")]
public sealed class AuthController : ControllerBase
{
    private readonly IUserRepository _users;
    private readonly IJwtTokenService _jwt;
    private readonly PasswordHasher<AppUser> _passwordHasher;

    public AuthController(
        IUserRepository users,
        IJwtTokenService jwt,
        PasswordHasher<AppUser> passwordHasher)
    {
        _users = users;
        _jwt = jwt;
        _passwordHasher = passwordHasher;
    }

    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult<LoginResponse>> Login([FromQuery] LoginRequest request, CancellationToken cancellationToken)
    {
        var user = await _users.GetByUsernameAsync(request.Username.Trim(), cancellationToken);
        if (user is null)
            return Unauthorized();

        var verification = _passwordHasher.VerifyHashedPassword(user, user.HashedPassword, request.Password);
        if (verification == PasswordVerificationResult.Failed)
            return Unauthorized();

        var (token, expiresAtUtc) = _jwt.CreateAccessToken(user);
        return Ok(new LoginResponse(token, expiresAtUtc));
    }
}
