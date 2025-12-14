using Microsoft.AspNetCore.Mvc;
using SistemaEscolarAPI.Application.DTOs.Materias;
using SistemaEscolarAPI.Application.Services;
using SistemaEscolarAPI.Domain.Entities;
using Microsoft.AspNetCore.Authorization;

[ApiController]
[Route("api/[controller]")]
public class MateriasController : ControllerBase
{
    private readonly MateriaService _service;

    public MateriasController(MateriaService service)
    {
        _service = service;
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var materias = await _service.GetAllAsync();

        var response = materias.Select(m => new MateriaResponseDto
        {
            Id = m.Id,
            IdColegio = m.IdColegio,
            Nombre = m.Nombre,
            Area = m.Area,
            NumeroEstudiantes = m.NumeroEstudiantes,
            DocenteAsignado = m.DocenteAsignado,
            Curso = m.Curso,
            Paralelo = m.Paralelo
        });

        return Ok(response);
    }

    [Authorize]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var m = await _service.GetByIdAsync(id);
        if (m == null) return NotFound();

        return Ok(new MateriaResponseDto
        {
            Id = m.Id,
            IdColegio = m.IdColegio,
            Nombre = m.Nombre,
            Area = m.Area,
            NumeroEstudiantes = m.NumeroEstudiantes,
            DocenteAsignado = m.DocenteAsignado,
            Curso = m.Curso,
            Paralelo = m.Paralelo
        });
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create(MateriaCreateDto dto)
    {
        var materia = new Materia
        {
            IdColegio = dto.IdColegio,
            Nombre = dto.Nombre,
            Area = dto.Area,
            NumeroEstudiantes = dto.NumeroEstudiantes,
            DocenteAsignado = dto.DocenteAsignado,
            Curso = dto.Curso,
            Paralelo = dto.Paralelo
        };

        await _service.CreateAsync(materia);

        return Ok(new MateriaResponseDto
        {
            Id = materia.Id,
            IdColegio = materia.IdColegio,
            Nombre = materia.Nombre,
            Area = materia.Area,
            NumeroEstudiantes = materia.NumeroEstudiantes,
            DocenteAsignado = materia.DocenteAsignado,
            Curso = materia.Curso,
            Paralelo = materia.Paralelo
        });
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, MateriaUpdateDto dto)
    {
        if (id != dto.Id) return BadRequest();

        var m = await _service.GetByIdAsync(id);
        if (m == null) return NotFound();

        m.IdColegio = dto.IdColegio;
        m.Nombre = dto.Nombre;
        m.Area = dto.Area;
        m.NumeroEstudiantes = dto.NumeroEstudiantes;
        m.DocenteAsignado = dto.DocenteAsignado;
        m.Curso = dto.Curso;
        m.Paralelo = dto.Paralelo;

        _service.Update(m);
        return NoContent();
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var m = await _service.GetByIdAsync(id);
        if (m == null) return NotFound();

        _service.Delete(m);
        return NoContent();
    }
}