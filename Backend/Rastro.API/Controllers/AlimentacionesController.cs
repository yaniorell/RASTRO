using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Rastro.API.Data;
using Rastro.API.Models;

namespace Rastro.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AlimentacionesController : ControllerBase
{
    private readonly RastroDbContext _context;

    public AlimentacionesController(RastroDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Alimentacione>>> ObtenerTodas(
        [FromQuery] int? animalId)
    {
        if (animalId <= 0)
            return BadRequest(new { mensaje = "El ID del animal debe ser mayor que cero." });

        var consulta = _context.Alimentaciones.AsNoTracking();
        if (animalId.HasValue)
            consulta = consulta.Where(a => a.AnimalId == animalId.Value);

        return Ok(await consulta.ToListAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Alimentacione>> ObtenerPorId(int id)
    {
        if (id <= 0)
            return BadRequest(new { mensaje = "El ID debe ser mayor que cero." });

        var registro = await _context.Alimentaciones
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.AlimentacionId == id);

        return registro == null
            ? NotFound(new { mensaje = "Registro de alimentación no encontrado." })
            : Ok(registro);
    }

    [HttpGet("animal/{animalId:int}")]
    public async Task<ActionResult<IEnumerable<Alimentacione>>> ObtenerPorAnimal(int animalId)
    {
        if (animalId <= 0)
            return BadRequest(new { mensaje = "El ID del animal debe ser mayor que cero." });

        if (!await _context.Animales.AnyAsync(a => a.AnimalId == animalId))
            return NotFound(new { mensaje = "Animal no encontrado." });

        var registros = await _context.Alimentaciones
            .AsNoTracking()
            .Where(a => a.AnimalId == animalId)
            .ToListAsync();
        return Ok(registros);
    }

    [HttpPost]
    public async Task<ActionResult<Alimentacione>> Registrar(AlimentacionCrearDto datos)
    {
        if (datos.FechaAlimentacion == default)
            return BadRequest(new { mensaje = "La fecha de alimentación es obligatoria." });

        var organizacionId = await _context.Animales
            .Where(a => a.AnimalId == datos.AnimalId)
            .Select(a => (int?)a.OrganizacionId)
            .FirstOrDefaultAsync();
        if (!organizacionId.HasValue)
            return BadRequest(new { mensaje = "El animal indicado no existe." });
        if (!await CuidadorPerteneceAOrganizacion(datos.CuidadorUsuarioId, organizacionId.Value))
            return BadRequest(new { mensaje = "El cuidador debe tener una membresía activa en la organización del animal." });

        var registro = new Alimentacione
        {
            AnimalId = datos.AnimalId,
            CuidadorUsuarioId = datos.CuidadorUsuarioId,
            TipoAlimento = datos.TipoAlimento.Trim(),
            Cantidad = datos.Cantidad,
            UnidadMedida = datos.UnidadMedida.Trim(),
            FechaAlimentacion = datos.FechaAlimentacion,
            Observaciones = datos.Observaciones
        };

        _context.Alimentaciones.Add(registro);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(ObtenerPorId), new { id = registro.AlimentacionId }, registro);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Modificar(int id, AlimentacionCrearDto datos)
    {
        if (id <= 0)
            return BadRequest(new { mensaje = "El ID debe ser mayor que cero." });
        if (datos.FechaAlimentacion == default)
            return BadRequest(new { mensaje = "La fecha de alimentación es obligatoria." });

        var registro = await _context.Alimentaciones
            .FirstOrDefaultAsync(a => a.AlimentacionId == id);
        if (registro == null)
            return NotFound(new { mensaje = "Registro de alimentación no encontrado." });

        var organizacionId = await _context.Animales
            .Where(a => a.AnimalId == datos.AnimalId)
            .Select(a => (int?)a.OrganizacionId)
            .FirstOrDefaultAsync();
        if (!organizacionId.HasValue)
            return BadRequest(new { mensaje = "El animal indicado no existe." });
        if (!await CuidadorPerteneceAOrganizacion(datos.CuidadorUsuarioId, organizacionId.Value))
            return BadRequest(new { mensaje = "El cuidador debe tener una membresía activa en la organización del animal." });

        registro.AnimalId = datos.AnimalId;
        registro.CuidadorUsuarioId = datos.CuidadorUsuarioId;
        registro.TipoAlimento = datos.TipoAlimento.Trim();
        registro.Cantidad = datos.Cantidad;
        registro.UnidadMedida = datos.UnidadMedida.Trim();
        registro.FechaAlimentacion = datos.FechaAlimentacion;
        registro.Observaciones = datos.Observaciones;

        await _context.SaveChangesAsync();
        return Ok(registro);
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

public class AlimentacionCrearDto
{
    [Range(1, int.MaxValue)]
    public int AnimalId { get; set; }

    [Range(1, int.MaxValue)]
    public int CuidadorUsuarioId { get; set; }

    [Required]
    [StringLength(150, MinimumLength = 1)]
    public string TipoAlimento { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.01", "99999999.99", ParseLimitsInInvariantCulture = true)]
    public decimal Cantidad { get; set; }

    [Required]
    [StringLength(30, MinimumLength = 1)]
    public string UnidadMedida { get; set; } = string.Empty;

    public DateTime FechaAlimentacion { get; set; }

    [StringLength(500)]
    public string? Observaciones { get; set; }
}
