using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Rastro.API.Data;
using Rastro.API.Models;

namespace Rastro.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportesController : ControllerBase
    {
        private readonly RastroDbContext _context;

        public ReportesController(RastroDbContext context)
        {
            _context = context;
        }

        // consultar todos los reportes
        [HttpGet]
        public async Task<IActionResult> ObtenerReportes()
        {
            var reportes = await _context.Reportes.ToListAsync();

            return Ok(reportes);
        }

        // consultar reporte por id
        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerReporte(int id)
        {
            var reporte = await _context.Reportes.FindAsync(id);

            if (reporte == null)
                return NotFound(new { mensaje = "Reporte no encontrado" });

            return Ok(reporte);
        }

        // registrar un reporte
        [HttpPost]
        public async Task<IActionResult> RegistrarReporte(Reporte reporte)
        {
            reporte.ReporteId = 0;
            reporte.SeguimientoCodigo = Guid.NewGuid();
            reporte.FechaReporte = DateTime.UtcNow;

            _context.Reportes.Add(reporte);

            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(ObtenerReporte),
                new { id = reporte.ReporteId },
                reporte
            );
        }

        // consultar reportes por estado
        [HttpGet("estado/{estado}")]
        public async Task<IActionResult> ObtenerReportesPorEstado(string estado)
        {
            var reportes = await _context.Reportes
                .Where(r => r.Estado == estado)
                .ToListAsync();

            return Ok(reportes);
        }

        // actualizar estado de un reporte
        [HttpPatch("{id}/estado")]
        public async Task<IActionResult> ActualizarEstado(int id, [FromBody] string estado)
        {
            var reporte = await _context.Reportes.FindAsync(id);

            if (reporte == null)
                return NotFound(new { mensaje = "Reporte no encontrado" });

            reporte.Estado = estado;
            reporte.FechaActualizacion = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                mensaje = "Estado actualizado correctamente",
                reporte
            });
        }
    }
}