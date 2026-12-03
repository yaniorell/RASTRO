using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Rastro.API.Data;
using Rastro.API.Models;

namespace Rastro.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CuidadosController : ControllerBase
{
    private readonly RastroDbContext _context;

    public CuidadosController(RastroDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Cuidado>>> ObtenerTodos(
        [FromQuery] int? animalId,
        [FromQuery] int? cuidadorUsuarioId)
    {
        if (animalId <= 0 || cuidadorUsuarioId <= 0)
            return BadRequest(new { mensaje = "Los IDs deben ser mayores que cero." });

        var consulta = _context.Cuidados.AsNoTracking();
        if (animalId.HasValue)
            consulta = consulta.Where(c => c.AnimalId == animalId.Value);
        if (cuidadorUsuarioId.HasValue)
            consulta = consulta.Where(c => c.CuidadorUsuarioId == cuidadorUsuarioId.Value);

        return Ok(await consulta.ToListAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Cuidado>> ObtenerPorId(int id)
    {
        if (id <= 0)
            return BadRequest(new { mensaje = "El ID debe ser mayor que cero." });

        var cuidado = await _context.Cuidados
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.CuidadoId == id);
        return cuidado == null
            ? NotFound(new { mensaje = "Registro de cuidado no encontrado." })
            : Ok(cuidado);
    }

    [HttpGet("animal/{animalId:int}")]
    public async Task<ActionResult<IEnumerable<Cuidado>>> ObtenerPorAnimal(int animalId)
    {
        if (animalId <= 0)
            return BadRequest(new { mensaje = "El ID del animal debe ser mayor que cero." });
        if (!await _context.Animales.AnyAsync(a => a.AnimalId == animalId))
            return NotFound(new { mensaje = "Animal no encontrado." });

        var cuidados = await _context.Cuidados
            .AsNoTracking()
            .Where(c => c.AnimalId == animalId)
            .ToListAsync();
        return Ok(cuidados);
    }

    [HttpPost]
    public async Task<ActionResult<Cuidado>> Registrar(CuidadoCrearDto datos)
    {
        if (datos.FechaCuidado == default)
            return BadRequest(new { mensaje = "La fecha del cuidado es obligatoria." });

        var organizacionId = await _context.Animales
            .Where(a => a.AnimalId == datos.AnimalId)
            .Select(a => (int?)a.OrganizacionId)
            .FirstOrDefaultAsync();
        if (!organizacionId.HasValue)
            return BadRequest(new { mensaje = "El animal indicado no existe." });
        if (!await CuidadorPerteneceAOrganizacion(datos.CuidadorUsuarioId, organizacionId.Value))
            return BadRequest(new { mensaje = "El cuidador debe tener una membresía activa en la organización del animal." });

        var cuidado = new Cuidado
        {
            AnimalId = datos.AnimalId,
            CuidadorUsuarioId = datos.CuidadorUsuarioId,
            FechaCuidado = datos.FechaCuidado,
            Tipo = datos.Tipo.Trim(),
            Descripcion = datos.Descripcion,
            Corregido = false,
            FechaCreacion = DateTime.UtcNow
        };

        _context.Cuidados.Add(cuidado);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(ObtenerPorId), new { id = cuidado.CuidadoId }, cuidado);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Modificar(int id, CuidadoCrearDto datos)
    {
        if (id <= 0)
            return BadRequest(new { mensaje = "El ID debe ser mayor que cero." });
        if (datos.FechaCuidado == default)
            return BadRequest(new { mensaje = "La fecha del cuidado es obligatoria." });

        var cuidado = await _context.Cuidados.FirstOrDefaultAsync(c => c.CuidadoId == id);
        if (cuidado == null)
            return NotFound(new { mensaje = "Registro de cuidado no encontrado." });
        if (cuidado.Corregido)
            return Conflict(new { mensaje = "No se puede modificar un registro de cuidado que ya fue corregido." });

        var organizacionId = await _context.Animales
            .Where(a => a.AnimalId == datos.AnimalId)
            .Select(a => (int?)a.OrganizacionId)
            .FirstOrDefaultAsync();
        if (!organizacionId.HasValue)
            return BadRequest(new { mensaje = "El animal indicado no existe." });
        if (!await CuidadorPerteneceAOrganizacion(datos.CuidadorUsuarioId, organizacionId.Value))
            return BadRequest(new { mensaje = "El cuidador debe tener una membresía activa en la organización del animal." });

        cuidado.AnimalId = datos.AnimalId;
        cuidado.CuidadorUsuarioId = datos.CuidadorUsuarioId;
        cuidado.FechaCuidado = datos.FechaCuidado;
        cuidado.Tipo = datos.Tipo.Trim();
        cuidado.Descripcion = datos.Descripcion;

        await _context.SaveChangesAsync();
        return Ok(cuidado);
    }

    [HttpPost("{id:int}/corregir")]
    public async Task<IActionResult> Corregir(int id, CuidadoCorregirDto datos)
    {
        if (id <= 0)
            return BadRequest(new { mensaje = "El ID debe ser mayor que cero." });

        var cuidado = await _context.Cuidados.FirstOrDefaultAsync(c => c.CuidadoId == id);
        if (cuidado == null)
            return NotFound(new { mensaje = "Registro de cuidado no encontrado." });
        if (cuidado.Corregido)
            return Conflict(new { mensaje = "Este registro ya fue corregido." });

        var organizacionId = await _context.Animales
            .Where(a => a.AnimalId == cuidado.AnimalId)
            .Select(a => (int?)a.OrganizacionId)
            .FirstOrDefaultAsync();
        if (!organizacionId.HasValue)
            return Conflict(new { mensaje = "No se encontró la organización del animal asociado." });

        var usuarioAutorizado = await _context.MiembrosOrganizacions
            .AnyAsync(m => m.UsuarioId == datos.CorregidoPorUsuarioId
                && m.OrganizacionId == organizacionId.Value
                && m.EstadoMembresia == "activo"
                && m.Usuario.Activo);
        if (!usuarioAutorizado)
            return BadRequest(new { mensaje = "El usuario debe tener una membresía activa en la organización del animal." });

        cuidado.Corregido = true;
        cuidado.CorregidoPorUsuarioId = datos.CorregidoPorUsuarioId;
        cuidado.FechaCorreccion = DateTime.UtcNow;
        cuidado.MotivoCorreccion = datos.MotivoCorreccion.Trim();

        await _context.SaveChangesAsync();
        return Ok(cuidado);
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

public class CuidadoCrearDto
{
    [Range(1, int.MaxValue)]
    public int AnimalId { get; set; }

    [Range(1, int.MaxValue)]
    public int CuidadorUsuarioId { get; set; }

    public DateTime FechaCuidado { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string Tipo { get; set; } = string.Empty;

    public string? Descripcion { get; set; }
}

public class CuidadoCorregirDto
{
    [Range(1, int.MaxValue)]
    public int CorregidoPorUsuarioId { get; set; }

    [Required]
    [StringLength(500, MinimumLength = 1)]
    public string MotivoCorreccion { get; set; } = string.Empty;
}
