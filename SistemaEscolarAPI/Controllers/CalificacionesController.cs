using Microsoft.AspNetCore.Mvc;
using SistemaEscolarAPI.Application.DTOs.Calificaciones;
using SistemaEscolarAPI.Application.Services;
using SistemaEscolarAPI.Domain.Entities;
using Microsoft.AspNetCore.Authorization;

[ApiController]
[Route("api/[controller]")]
public class CalificacionesController : ControllerBase
{
    private readonly CalificacionService _service;

    public CalificacionesController(CalificacionService service)
    {
        _service = service;
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var calificaciones = await _service.GetAllAsync();

        var response = calificaciones.Select(c => new CalificacionResponseDto
        {
            Id = c.Id,
            IdColegio = c.IdColegio,
            IdMateria = c.IdMateria,
            IdUsuario = c.IdUsuario,
            Calificacion = c.Valor
        });

        return Ok(response);
    }

    [Authorize]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var c = await _service.GetByIdAsync(id);
        if (c == null) return NotFound();

        return Ok(new CalificacionResponseDto
        {
            Id = c.Id,
            IdColegio = c.IdColegio,
            IdMateria = c.IdMateria,
            IdUsuario = c.IdUsuario,
            Calificacion = c.Valor
        });
    }

    [Authorize(Roles = "Admin,Docente")]
    [HttpPost]
    public async Task<IActionResult> Create(CalificacionCreateDto dto)
    {
        var calificacion = new Calificacion
        {
            IdColegio = dto.IdColegio,
            IdMateria = dto.IdMateria,
            IdUsuario = dto.IdUsuario,
            Valor = dto.Calificacion
        };

        await _service.CreateAsync(calificacion);

        return Ok(new CalificacionResponseDto
        {
            Id = calificacion.Id,
            IdColegio = calificacion.IdColegio,
            IdMateria = calificacion.IdMateria,
            IdUsuario = calificacion.IdUsuario,
            Calificacion = calificacion.Valor
        });
    }

    [Authorize(Roles = "Admin,Docente")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, CalificacionUpdateDto dto)
    {
        if (id != dto.Id) return BadRequest();

        var c = await _service.GetByIdAsync(id);
        if (c == null) return NotFound();

        c.Valor = dto.Calificacion;

        _service.Update(c);
        return NoContent();
    }
    [Authorize(Roles = "Admin,Docente")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var c = await _service.GetByIdAsync(id);
        if (c == null) return NotFound();

        _service.Delete(c);
        return NoContent();
    }
}
