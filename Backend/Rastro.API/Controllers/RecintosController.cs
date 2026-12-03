using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Rastro.API.Data;
using Rastro.API.Models;

namespace Rastro.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RecintosController : ControllerBase
{
    private static readonly string[] EstadosPermitidos = ["activo", "mantenimiento", "inactivo"];
    private readonly RastroDbContext _context;

    public RecintosController(RastroDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Recinto>>> ObtenerTodos()
    {
        return Ok(await _context.Recintos.AsNoTracking().ToListAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Recinto>> ObtenerPorId(int id)
    {
        if (id <= 0)
            return BadRequest(new { mensaje = "El ID debe ser mayor que cero." });

        var recinto = await _context.Recintos
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.RecintoId == id);
        return recinto == null
            ? NotFound(new { mensaje = "Recinto no encontrado." })
            : Ok(recinto);
    }

    [HttpGet("organizacion/{organizacionId:int}")]
    public async Task<ActionResult<IEnumerable<Recinto>>> ObtenerPorOrganizacion(int organizacionId)
    {
        if (organizacionId <= 0)
            return BadRequest(new { mensaje = "El ID de la organización debe ser mayor que cero." });
        if (!await _context.Organizaciones.AnyAsync(o => o.OrganizacionId == organizacionId))
            return NotFound(new { mensaje = "Organización no encontrada." });

        var recintos = await _context.Recintos
            .AsNoTracking()
            .Where(r => r.OrganizacionId == organizacionId)
            .ToListAsync();
        return Ok(recintos);
    }

    [HttpPost]
    public async Task<ActionResult<Recinto>> Registrar(RecintoCrearDto datos)
    {
        if (!EstadosPermitidos.Contains(datos.Estado))
            return BadRequest(new { mensaje = "El estado debe ser activo, mantenimiento o inactivo." });
        if (!await _context.Organizaciones.AnyAsync(o =>
                o.OrganizacionId == datos.OrganizacionId && o.Activa))
            return BadRequest(new { mensaje = "La organización indicada no existe o está inactiva." });

        var recinto = new Recinto
        {
            OrganizacionId = datos.OrganizacionId,
            Nombre = datos.Nombre.Trim(),
            Tipo = datos.Tipo.Trim(),
            Capacidad = datos.Capacidad,
            Ubicacion = datos.Ubicacion?.Trim(),
            Estado = datos.Estado,
            Descripcion = datos.Descripcion?.Trim(),
            FechaCreacion = DateTime.UtcNow
        };

        _context.Recintos.Add(recinto);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(ObtenerPorId), new { id = recinto.RecintoId }, recinto);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Modificar(int id, RecintoCrearDto datos)
    {
        if (id <= 0)
            return BadRequest(new { mensaje = "El ID debe ser mayor que cero." });
        if (!EstadosPermitidos.Contains(datos.Estado))
            return BadRequest(new { mensaje = "El estado debe ser activo, mantenimiento o inactivo." });

        var recinto = await _context.Recintos.FirstOrDefaultAsync(r => r.RecintoId == id);
        if (recinto == null)
            return NotFound(new { mensaje = "Recinto no encontrado." });
        if (datos.OrganizacionId != recinto.OrganizacionId)
            return BadRequest(new { mensaje = "No se puede cambiar la organización de un recinto existente." });

        var animalesAsignados = await _context.AnimalesRecintos
            .CountAsync(a => a.RecintoId == id && a.FechaSalida == null);
        if (datos.Capacidad < animalesAsignados)
            return Conflict(new { mensaje = "La capacidad no puede ser menor que la cantidad actual de animales asignados." });

        recinto.Nombre = datos.Nombre.Trim();
        recinto.Tipo = datos.Tipo.Trim();
        recinto.Capacidad = datos.Capacidad;
        recinto.Ubicacion = datos.Ubicacion?.Trim();
        recinto.Estado = datos.Estado;
        recinto.Descripcion = datos.Descripcion?.Trim();

        await _context.SaveChangesAsync();
        return Ok(recinto);
    }
}

public class RecintoCrearDto
{
    [Range(1, int.MaxValue)]
    public int OrganizacionId { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string Tipo { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int Capacidad { get; set; }

    [StringLength(200)]
    public string? Ubicacion { get; set; }

    [Required]
    public string Estado { get; set; } = "activo";

    [StringLength(500)]
    public string? Descripcion { get; set; }
}
