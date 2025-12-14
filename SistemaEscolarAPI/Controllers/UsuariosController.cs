using Microsoft.AspNetCore.Mvc;
using SistemaEscolarAPI.Application.DTOs.Usuarios;
using SistemaEscolarAPI.Application.Services;
using SistemaEscolarAPI.Domain.Entities;
using Microsoft.AspNetCore.Authorization;

[ApiController]
[Route("api/[controller]")]
public class UsuariosController : ControllerBase
{
    private readonly UsuarioService _service;

    public UsuariosController(UsuarioService service)
    {
        _service = service;
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var usuarios = await _service.GetAllAsync();
        var response = usuarios.Select(u => new UsuarioResponseDto
        {
            Id = u.Id,
            NombreCompleto = u.NombreCompleto,
            Username = u.Username,
            CorreoElectronico = u.CorreoElectronico,
            Rol = u.Rol
        });
        return Ok(response);
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var u = await _service.GetByIdAsync(id);
        if (u == null) return NotFound();

        return Ok(new UsuarioResponseDto
        {
            Id = u.Id,
            NombreCompleto = u.NombreCompleto,
            Username = u.Username,
            CorreoElectronico = u.CorreoElectronico,
            Rol = u.Rol
        });
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create(UsuarioCreateDto dto)
    {
        var usuario = new Usuario
        {
            NombreCompleto = dto.NombreCompleto,
            Username = dto.Username,
            Password = dto.Password, // luego será hash
            CorreoElectronico = dto.CorreoElectronico,
            Rol = dto.Rol
        };

        await _service.CreateAsync(usuario);

        return Ok(new UsuarioResponseDto
        {
            Id = usuario.Id,
            NombreCompleto = usuario.NombreCompleto,
            Username = usuario.Username,
            CorreoElectronico = usuario.CorreoElectronico,
            Rol = usuario.Rol
        });
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UsuarioUpdateDto dto)
    {
        if (id != dto.Id) return BadRequest();

        var u = await _service.GetByIdAsync(id);
        if (u == null) return NotFound();

        u.NombreCompleto = dto.NombreCompleto;
        u.CorreoElectronico = dto.CorreoElectronico;
        u.Rol = dto.Rol;

        _service.Update(u);
        return NoContent();
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var u = await _service.GetByIdAsync(id);
        if (u == null) return NotFound();

        _service.Delete(u);
        return NoContent();
    }
}
