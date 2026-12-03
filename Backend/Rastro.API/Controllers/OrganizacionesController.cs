using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Rastro.API.Data;
using Rastro.API.Models;

namespace Rastro.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrganizacionesController : ControllerBase
    {
        private readonly RastroDbContext _context;

        public OrganizacionesController(RastroDbContext context)
        {
            _context = context;
        }

        // consultar todas las organizaciones
        [HttpGet]
        public async Task<IActionResult> ObtenerOrganizaciones()
        {
            var organizaciones = await _context.Organizaciones.ToListAsync();

            return Ok(organizaciones);
        }

        // consultar una organizacion por id
        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerOrganizacion(int id)
        {
            var organizacion = await _context.Organizaciones.FindAsync(id);

            if (organizacion == null)
                return NotFound(new { mensaje = "Organizacion no encontrada" });

            return Ok(organizacion);
        }

        // registrar una organizacion
        [HttpPost]
        public async Task<IActionResult> RegistrarOrganizacion(Organizacione organizacion)
        {
            _context.Organizaciones.Add(organizacion);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                mensaje = "Organizacion registrada correctamente",
                organizacion
            });
        }

        // actualizar una organizacion
        [HttpPut("{id}")]
        public async Task<IActionResult> ActualizarOrganizacion(int id, Organizacione organizacion)
        {
            if (id != organizacion.OrganizacionId)
                return BadRequest();

            _context.Entry(organizacion).State = EntityState.Modified;

            await _context.SaveChangesAsync();

            return Ok(new { mensaje = "Organizacion actualizada correctamente" });
        }

        // eliminar una organizacion
        [HttpDelete("{id}")]
        public async Task<IActionResult> EliminarOrganizacion(int id)
        {
            var organizacion = await _context.Organizaciones.FindAsync(id);

            if (organizacion == null)
                return NotFound();

            _context.Organizaciones.Remove(organizacion);

            await _context.SaveChangesAsync();

            return Ok(new { mensaje = "Organizacion eliminada correctamente" });
        }

        // consultar organizaciones activas
        [HttpGet("activas")]
        public async Task<IActionResult> ObtenerOrganizacionesActivas()
        {
            var organizaciones = await _context.Organizaciones
                .Where(o => o.Activa)
                .ToListAsync();

            return Ok(organizaciones);
        }
    }
}