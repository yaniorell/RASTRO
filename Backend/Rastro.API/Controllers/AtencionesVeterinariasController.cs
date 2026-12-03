using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Rastro.API.Data;
using Rastro.API.Models;

namespace Rastro.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AtencionesVeterinariasController : ControllerBase
{
    private readonly RastroDbContext _context;

    public AtencionesVeterinariasController(RastroDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AtencionesVeterinaria>>> ObtenerTodas(
        [FromQuery] int? animalId)
    {
        if (animalId <= 0)
            return BadRequest(new { mensaje = "El ID del animal debe ser mayor que cero." });

        var consulta = _context.AtencionesVeterinarias.AsNoTracking();
        if (animalId.HasValue)
            consulta = consulta.Where(a => a.AnimalId == animalId.Value);

        return Ok(await consulta.ToListAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AtencionesVeterinaria>> ObtenerPorId(int id)
    {
        if (id <= 0)
            return BadRequest(new { mensaje = "El ID debe ser mayor que cero." });

        var atencion = await _context.AtencionesVeterinarias
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.AtencionId == id);

        return atencion == null
            ? NotFound(new { mensaje = "Atención veterinaria no encontrada." })
            : Ok(atencion);
    }

    [HttpPost]
    public async Task<ActionResult<AtencionesVeterinaria>> Registrar(AtencionCrearDto datos)
    {
        if (datos.FechaAtencion == default)
            return BadRequest(new { mensaje = "La fecha de atención es obligatoria." });

        var organizacionId = await _context.Animales
            .Where(a => a.AnimalId == datos.AnimalId)
            .Select(a => (int?)a.OrganizacionId)
            .FirstOrDefaultAsync();

        if (!organizacionId.HasValue)
            return BadRequest(new { mensaje = "El animal indicado no existe." });

        if (!await VeterinarioPerteneceAOrganizacion(datos.VeterinarioUsuarioId, organizacionId.Value))
            return BadRequest(new { mensaje = "El veterinario debe tener una membresía activa en la organización del animal." });

        var atencion = new AtencionesVeterinaria
        {
            AnimalId = datos.AnimalId,
            VeterinarioUsuarioId = datos.VeterinarioUsuarioId,
            FechaAtencion = datos.FechaAtencion,
            Tipo = datos.Tipo.Trim(),
            Diagnostico = datos.Diagnostico,
            Tratamiento = datos.Tratamiento,
            Medicamentos = datos.Medicamentos,
            Observaciones = datos.Observaciones,
            Corregida = false,
            FechaCreacion = DateTime.UtcNow
        };

        _context.AtencionesVeterinarias.Add(atencion);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(ObtenerPorId), new { id = atencion.AtencionId }, atencion);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Modificar(int id, AtencionCrearDto datos)
    {
        if (id <= 0)
            return BadRequest(new { mensaje = "El ID debe ser mayor que cero." });
        if (datos.FechaAtencion == default)
            return BadRequest(new { mensaje = "La fecha de atención es obligatoria." });

        var atencion = await _context.AtencionesVeterinarias
            .FirstOrDefaultAsync(a => a.AtencionId == id);

        if (atencion == null)
            return NotFound(new { mensaje = "Atención veterinaria no encontrada." });
        if (atencion.Corregida)
            return Conflict(new { mensaje = "No se puede modificar una atención que ya fue corregida." });

        var organizacionId = await _context.Animales
            .Where(a => a.AnimalId == datos.AnimalId)
            .Select(a => (int?)a.OrganizacionId)
            .FirstOrDefaultAsync();

        if (!organizacionId.HasValue)
            return BadRequest(new { mensaje = "El animal indicado no existe." });
        if (!await VeterinarioPerteneceAOrganizacion(datos.VeterinarioUsuarioId, organizacionId.Value))
            return BadRequest(new { mensaje = "El veterinario debe tener una membresía activa en la organización del animal." });

        atencion.AnimalId = datos.AnimalId;
        atencion.VeterinarioUsuarioId = datos.VeterinarioUsuarioId;
        atencion.FechaAtencion = datos.FechaAtencion;
        atencion.Tipo = datos.Tipo.Trim();
        atencion.Diagnostico = datos.Diagnostico;
        atencion.Tratamiento = datos.Tratamiento;
        atencion.Medicamentos = datos.Medicamentos;
        atencion.Observaciones = datos.Observaciones;

        await _context.SaveChangesAsync();
        return Ok(atencion);
    }

    [HttpPost("{id:int}/corregir")]
    public async Task<IActionResult> Corregir(int id, AtencionCorregirDto datos)
    {
        if (id <= 0)
            return BadRequest(new { mensaje = "El ID debe ser mayor que cero." });

        var atencion = await _context.AtencionesVeterinarias
            .FirstOrDefaultAsync(a => a.AtencionId == id);

        if (atencion == null)
            return NotFound(new { mensaje = "Atención veterinaria no encontrada." });
        if (atencion.Corregida)
            return Conflict(new { mensaje = "Esta atención ya fue corregida." });

        var organizacionId = await _context.Animales
            .Where(a => a.AnimalId == atencion.AnimalId)
            .Select(a => (int?)a.OrganizacionId)
            .FirstOrDefaultAsync();
        if (!organizacionId.HasValue)
            return Conflict(new { mensaje = "No se encontró la organización del animal asociado." });

        var usuarioAutorizado = await _context.MiembrosOrganizacions
            .AnyAsync(m => m.UsuarioId == datos.CorregidaPorUsuarioId
                && m.OrganizacionId == organizacionId.Value
                && m.EstadoMembresia == "activo"
                && m.Usuario.Activo);
        if (!usuarioAutorizado)
            return BadRequest(new { mensaje = "El usuario debe tener una membresía activa en la organización del animal." });

        atencion.Corregida = true;
        atencion.CorregidaPorUsuarioId = datos.CorregidaPorUsuarioId;
        atencion.FechaCorreccion = DateTime.UtcNow;
        atencion.MotivoCorreccion = datos.MotivoCorreccion.Trim();

        await _context.SaveChangesAsync();
        return Ok(atencion);
    }

    private Task<bool> VeterinarioPerteneceAOrganizacion(int usuarioId, int organizacionId)
    {
        string[] rolesPermitidos = ["veterinario", "administradorOrganizacion"];
        return _context.MiembrosOrganizacions.AnyAsync(m =>
            m.UsuarioId == usuarioId
            && m.OrganizacionId == organizacionId
            && m.EstadoMembresia == "activo"
            && m.Usuario.Activo
            && rolesPermitidos.Contains(m.Rol.Nombre));
    }
}

public class AtencionCrearDto
{
    [Range(1, int.MaxValue)]
    public int AnimalId { get; set; }

    [Range(1, int.MaxValue)]
    public int VeterinarioUsuarioId { get; set; }

    public DateTime FechaAtencion { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string Tipo { get; set; } = string.Empty;

    public string? Diagnostico { get; set; }

    public string? Tratamiento { get; set; }

    public string? Medicamentos { get; set; }

    public string? Observaciones { get; set; }
}

public class AtencionCorregirDto
{
    [Range(1, int.MaxValue)]
    public int CorregidaPorUsuarioId { get; set; }

    [Required]
    [StringLength(500, MinimumLength = 1)]
    public string MotivoCorreccion { get; set; } = string.Empty;
}
