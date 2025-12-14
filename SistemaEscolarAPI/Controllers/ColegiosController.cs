using Microsoft.AspNetCore.Mvc;
using SistemaEscolarAPI.Application.DTOs.Colegios;
using SistemaEscolarAPI.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using System.Data;

[ApiController]
[Route("api/[controller]")]
public class ColegiosController : ControllerBase
{
    private readonly ColegioService _service;

    public ColegiosController(ColegioService service)
    {
        _service = service;
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var colegios = await _service.GetAllAsync();

        var response = colegios.Select(c => new ColegioResponseDto
        {
            Id = c.Id,
            Nombre = c.Nombre,
            TipoColegio = c.TipoColegio
        });

        return Ok(response);
    }

    [Authorize]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var colegio = await _service.GetByIdAsync(id);
        if (colegio == null) return NotFound();

        var response = new ColegioResponseDto
        {
            Id = colegio.Id,
            Nombre = colegio.Nombre,
            TipoColegio = colegio.TipoColegio
        };

        return Ok(response);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create(ColegioCreateDto dto)
    {
        var colegio = new Colegio
        {
            Nombre = dto.Nombre,
            TipoColegio = dto.TipoColegio
        };

        await _service.CreateAsync(colegio);

        var response = new ColegioResponseDto
        {
            Id = colegio.Id,
            Nombre = colegio.Nombre,
            TipoColegio = colegio.TipoColegio
        };

        return Ok(response);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, ColegioUpdateDto dto)
    {
        if (id != dto.Id) return BadRequest("El id no coincide.");

        var colegio = await _service.GetByIdAsync(id);
        if (colegio == null) return NotFound();

        colegio.Nombre = dto.Nombre;
        colegio.TipoColegio = dto.TipoColegio;

        _service.Update(colegio);
        return NoContent();
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var colegio = await _service.GetByIdAsync(id);
        if (colegio == null) return NotFound();

        _service.Delete(colegio);
        return NoContent();
    }
}
