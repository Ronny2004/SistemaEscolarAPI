using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using SistemaEscolarAPI.Application.DTOs.Auth;
using SistemaEscolarAPI.Application.Services;
using SistemaEscolarAPI.Domain.Entities;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IConfiguration _config;
    private readonly UsuarioService _usuarioService;

    public AuthController(IConfiguration config, UsuarioService usuarioService)
    {
        _config = config;
        _usuarioService = usuarioService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequestDto dto)
    {
        // ⚠️ Por ahora simple (sin hash)
        var usuarios = await _usuarioService.GetAllAsync();
        var usuario = usuarios.FirstOrDefault(u =>
            u.Username == dto.Username && u.Password == dto.Password);

        if (usuario == null)
            return Unauthorized("Credenciales inválidas");

        var jwtSettings = _config.GetSection("Jwt");

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, usuario.Username),
            new Claim(ClaimTypes.Role, usuario.Rol)
        };

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwtSettings["Key"])
        );

        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var expiration = DateTime.UtcNow.AddMinutes(
            int.Parse(jwtSettings["ExpireMinutes"])
        );

        var token = new JwtSecurityToken(
            issuer: jwtSettings["Issuer"],
            audience: jwtSettings["Audience"],
            claims: claims,
            expires: expiration,
            signingCredentials: creds
        );

        return Ok(new LoginResponseDto
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            Expiration = expiration
        });
    }
}
