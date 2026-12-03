using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Rastro.API.Data;
using Rastro.API.Models;

namespace Rastro.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AsignacionCuidadoresController : ControllerBase
{
    private readonly RastroDbContext _context;

    public AsignacionCuidadoresController(RastroDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AsignacionCuidadore>>> ObtenerTodas(
        [FromQuery] int? animalId,
        [FromQuery] int? cuidadorUsuarioId)
    {
        if (animalId <= 0 || cuidadorUsuarioId <= 0)
            return BadRequest(new { mensaje = "Los IDs deben ser mayores que cero." });

        var consulta = _context.AsignacionCuidadores.AsNoTracking();
        if (animalId.HasValue)
            consulta = consulta.Where(a => a.AnimalId == animalId.Value);
        if (cuidadorUsuarioId.HasValue)
            consulta = consulta.Where(a => a.CuidadorUsuarioId == cuidadorUsuarioId.Value);

        return Ok(await consulta.ToListAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AsignacionCuidadore>> ObtenerPorId(int id)
    {
        if (id <= 0)
            return BadRequest(new { mensaje = "El ID debe ser mayor que cero." });

        var asignacion = await _context.AsignacionCuidadores
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.AsignacionId == id);
        return asignacion == null
            ? NotFound(new { mensaje = "Asignación de cuidador no encontrada." })
            : Ok(asignacion);
    }

    [HttpPost]
    public async Task<ActionResult<AsignacionCuidadore>> Asignar(AsignacionCuidadorCrearDto datos)
    {
        if (datos.FechaAsignacion == default)
            return BadRequest(new { mensaje = "La fecha de asignación es obligatoria." });

        var organizacionId = await _context.Animales
            .Where(a => a.AnimalId == datos.AnimalId)
            .Select(a => (int?)a.OrganizacionId)
            .FirstOrDefaultAsync();
        if (!organizacionId.HasValue)
            return BadRequest(new { mensaje = "El animal indicado no existe." });
        if (!await CuidadorPerteneceAOrganizacion(datos.CuidadorUsuarioId, organizacionId.Value))
            return BadRequest(new { mensaje = "El cuidador debe tener una membresía activa en la organización del animal." });

        var asignacionActivaExiste = await _context.AsignacionCuidadores
            .AnyAsync(a => a.AnimalId == datos.AnimalId
                && a.CuidadorUsuarioId == datos.CuidadorUsuarioId
                && a.Estado == "activa");
        if (asignacionActivaExiste)
            return Conflict(new { mensaje = "Ya existe una asignación activa de este cuidador para el animal." });

        var asignacion = new AsignacionCuidadore
        {
            AnimalId = datos.AnimalId,
            CuidadorUsuarioId = datos.CuidadorUsuarioId,
            FechaAsignacion = datos.FechaAsignacion,
            Estado = "activa",
            Observaciones = datos.Observaciones?.Trim()
        };

        _context.AsignacionCuidadores.Add(asignacion);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(ObtenerPorId), new { id = asignacion.AsignacionId }, asignacion);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Modificar(int id, AsignacionCuidadorModificarDto datos)
    {
        if (id <= 0)
            return BadRequest(new { mensaje = "El ID debe ser mayor que cero." });
        if (datos.FechaAsignacion == default)
            return BadRequest(new { mensaje = "La fecha de asignación es obligatoria." });

        var asignacion = await _context.AsignacionCuidadores
            .FirstOrDefaultAsync(a => a.AsignacionId == id);
        if (asignacion == null)
            return NotFound(new { mensaje = "Asignación de cuidador no encontrada." });
        if (asignacion.Estado != "activa")
            return Conflict(new { mensaje = "No se puede modificar una asignación finalizada o cancelada." });

        var organizacionId = await _context.Animales
            .Where(a => a.AnimalId == datos.AnimalId)
            .Select(a => (int?)a.OrganizacionId)
            .FirstOrDefaultAsync();
        if (!organizacionId.HasValue)
            return BadRequest(new { mensaje = "El animal indicado no existe." });
        if (!await CuidadorPerteneceAOrganizacion(datos.CuidadorUsuarioId, organizacionId.Value))
            return BadRequest(new { mensaje = "El cuidador debe tener una membresía activa en la organización del animal." });

        var duplicada = await _context.AsignacionCuidadores.AnyAsync(a =>
            a.AsignacionId != id
            && a.AnimalId == datos.AnimalId
            && a.CuidadorUsuarioId == datos.CuidadorUsuarioId
            && a.Estado == "activa");
        if (duplicada)
            return Conflict(new { mensaje = "Ya existe otra asignación activa de este cuidador para el animal." });

        asignacion.AnimalId = datos.AnimalId;
        asignacion.CuidadorUsuarioId = datos.CuidadorUsuarioId;
        asignacion.FechaAsignacion = datos.FechaAsignacion;
        asignacion.Observaciones = datos.Observaciones?.Trim();

        await _context.SaveChangesAsync();
        return Ok(asignacion);
    }

    [HttpPost("{id:int}/finalizar")]
    public async Task<IActionResult> Finalizar(int id, AsignacionCuidadorFinalizarDto datos)
    {
        if (id <= 0)
            return BadRequest(new { mensaje = "El ID debe ser mayor que cero." });

        var asignacion = await _context.AsignacionCuidadores
            .FirstOrDefaultAsync(a => a.AsignacionId == id);
        if (asignacion == null)
            return NotFound(new { mensaje = "Asignación de cuidador no encontrada." });
        if (asignacion.Estado != "activa")
            return Conflict(new { mensaje = "La asignación ya fue finalizada o cancelada." });

        var fechaFinalizacion = datos.FechaFinalizacion ?? DateTime.UtcNow;
        if (fechaFinalizacion < asignacion.FechaAsignacion)
            return BadRequest(new { mensaje = "La fecha de finalización no puede ser anterior a la asignación." });

        asignacion.FechaFinalizacion = fechaFinalizacion;
        asignacion.Estado = "finalizada";
        await _context.SaveChangesAsync();
        return Ok(asignacion);
    }

    private Task<bool> CuidadorPerteneceAOrganizacion(int usuarioId, int organizacionId)
    {
        string[] rolesPermitidos = ["cuidador", "veterinario", "administradorOrganizacion"];
        return _context.MiembrosOrganizacions.AnyAsync(m =>
            m.UsuarioId == usuarioId
            && m.OrganizacionId == organizacionId
            && m.EstadoMembresia == "activo"
            && m.Usuario.Activo
            && rolesPermitidos.Contains(m.Rol.Nombre));
    }
}

public class AsignacionCuidadorCrearDto
{
    [Range(1, int.MaxValue)]
    public int AnimalId { get; set; }

    [Range(1, int.MaxValue)]
    public int CuidadorUsuarioId { get; set; }

    public DateTime FechaAsignacion { get; set; }

    [StringLength(500)]
    public string? Observaciones { get; set; }
}

public class AsignacionCuidadorModificarDto
{
    [Range(1, int.MaxValue)]
    public int AnimalId { get; set; }

    [Range(1, int.MaxValue)]
    public int CuidadorUsuarioId { get; set; }

    public DateTime FechaAsignacion { get; set; }

    [StringLength(500)]
    public string? Observaciones { get; set; }
}

public class AsignacionCuidadorFinalizarDto
{
    public DateTime? FechaFinalizacion { get; set; }
}
