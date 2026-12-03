using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Rastro.API.Data;
using Rastro.API.Models;

namespace Rastro.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AnimalesRecintosController : ControllerBase
{
    private readonly RastroDbContext _context;

    public AnimalesRecintosController(RastroDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AnimalesRecinto>>> ObtenerTodas(
        [FromQuery] int? animalId,
        [FromQuery] int? recintoId)
    {
        if (animalId <= 0 || recintoId <= 0)
            return BadRequest(new { mensaje = "Los IDs deben ser mayores que cero." });

        var consulta = _context.AnimalesRecintos.AsNoTracking();
        if (animalId.HasValue)
            consulta = consulta.Where(a => a.AnimalId == animalId.Value);
        if (recintoId.HasValue)
            consulta = consulta.Where(a => a.RecintoId == recintoId.Value);

        return Ok(await consulta.ToListAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AnimalesRecinto>> ObtenerPorId(int id)
    {
        if (id <= 0)
            return BadRequest(new { mensaje = "El ID debe ser mayor que cero." });

        var asignacion = await _context.AnimalesRecintos
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.AsignacionRecintoId == id);
        return asignacion == null
            ? NotFound(new { mensaje = "Asignación de recinto no encontrada." })
            : Ok(asignacion);
    }

    [HttpGet("animal/{animalId:int}")]
    public async Task<ActionResult<IEnumerable<AnimalesRecinto>>> ObtenerPorAnimal(int animalId)
    {
        if (animalId <= 0)
            return BadRequest(new { mensaje = "El ID del animal debe ser mayor que cero." });
        if (!await _context.Animales.AnyAsync(a => a.AnimalId == animalId))
            return NotFound(new { mensaje = "Animal no encontrado." });

        var asignaciones = await _context.AnimalesRecintos
            .AsNoTracking()
            .Where(a => a.AnimalId == animalId)
            .ToListAsync();
        return Ok(asignaciones);
    }

    [HttpPost]
    public async Task<ActionResult<AnimalesRecinto>> Asignar(AnimalRecintoCrearDto datos)
    {
        var animal = await _context.Animales
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.AnimalId == datos.AnimalId);
        if (animal == null)
            return BadRequest(new { mensaje = "El animal indicado no existe." });

        var recinto = await _context.Recintos
            .FirstOrDefaultAsync(r => r.RecintoId == datos.RecintoId);
        if (recinto == null)
            return BadRequest(new { mensaje = "El recinto indicado no existe." });
        if (recinto.Estado != "activo")
            return Conflict(new { mensaje = "No se pueden asignar animales a un recinto que no está activo." });
        if (animal.OrganizacionId != recinto.OrganizacionId)
            return BadRequest(new { mensaje = "El recinto y el animal deben pertenecer a la misma organización." });

        var yaAsignado = await _context.AnimalesRecintos
            .AnyAsync(a => a.AnimalId == datos.AnimalId && a.FechaSalida == null);
        if (yaAsignado)
            return Conflict(new { mensaje = "El animal ya tiene una asignación de recinto activa." });

        var ocupacion = await _context.AnimalesRecintos
            .CountAsync(a => a.RecintoId == datos.RecintoId && a.FechaSalida == null);
        if (ocupacion >= recinto.Capacidad)
            return Conflict(new { mensaje = "El recinto alcanzó su capacidad." });

        var asignacion = new AnimalesRecinto
        {
            AnimalId = datos.AnimalId,
            RecintoId = datos.RecintoId,
            FechaIngreso = datos.FechaIngreso ?? DateTime.UtcNow,
            Observaciones = datos.Observaciones?.Trim()
        };
        if (asignacion.FechaIngreso == default)
            return BadRequest(new { mensaje = "La fecha de ingreso no es válida." });

        _context.AnimalesRecintos.Add(asignacion);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(ObtenerPorId),
            new { id = asignacion.AsignacionRecintoId }, asignacion);
    }

    [HttpPost("{id:int}/salida")]
    public async Task<IActionResult> RegistrarSalida(int id, AnimalRecintoSalidaDto datos)
    {
        if (id <= 0)
            return BadRequest(new { mensaje = "El ID debe ser mayor que cero." });

        var asignacion = await _context.AnimalesRecintos
            .FirstOrDefaultAsync(a => a.AsignacionRecintoId == id);
        if (asignacion == null)
            return NotFound(new { mensaje = "Asignación de recinto no encontrada." });
        if (asignacion.FechaSalida.HasValue)
            return Conflict(new { mensaje = "La asignación ya tiene una fecha de salida." });

        var fechaSalida = datos.FechaSalida ?? DateTime.UtcNow;
        if (fechaSalida < asignacion.FechaIngreso)
            return BadRequest(new { mensaje = "La fecha de salida no puede ser anterior a la fecha de ingreso." });

        asignacion.FechaSalida = fechaSalida;
        await _context.SaveChangesAsync();
        return Ok(asignacion);
    }
}

public class AnimalRecintoCrearDto
{
    [Range(1, int.MaxValue)]
    public int AnimalId { get; set; }

    [Range(1, int.MaxValue)]
    public int RecintoId { get; set; }

    public DateTime? FechaIngreso { get; set; }

    [StringLength(500)]
    public string? Observaciones { get; set; }
}

public class AnimalRecintoSalidaDto
{
    public DateTime? FechaSalida { get; set; }
}
