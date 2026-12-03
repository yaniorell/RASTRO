using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Rastro.API.Data;
using Rastro.API.Models;

namespace Rastro.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AnimalesController : ControllerBase
    {
        private readonly RastroDbContext _context;

        public AnimalesController(RastroDbContext context)
        {
            _context = context;
        }

        // consultar todos los animales
        [HttpGet]
        public async Task<IActionResult> ObtenerAnimales()
        {
            var animales = await _context.Animales.ToListAsync();

            return Ok(animales);
        }

        // consultar un animal por id
        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerAnimal(int id)
        {
            var animal = await _context.Animales.FindAsync(id);

            if (animal == null)
                return NotFound(new { mensaje = "Animal no encontrado" });

            return Ok(animal);
        }

        // registrar un animal
        [HttpPost]
        public async Task<IActionResult> RegistrarAnimal(Animale animal)
        {
            _context.Animales.Add(animal);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                mensaje = "Animal registrado correctamente",
                animal
            });
        }

        // actualizar un animal
        [HttpPut("{id}")]
        public async Task<IActionResult> ActualizarAnimal(int id, Animale animal)
        {
            if (id != animal.AnimalId)
                return BadRequest();

            _context.Entry(animal).State = EntityState.Modified;

            await _context.SaveChangesAsync();

            return Ok(new { mensaje = "Animal actualizado correctamente" });
        }

        // eliminar un animal
        [HttpDelete("{id}")]
        public async Task<IActionResult> EliminarAnimal(int id)
        {
            var animal = await _context.Animales.FindAsync(id);

            if (animal == null)
                return NotFound();

            _context.Animales.Remove(animal);

            await _context.SaveChangesAsync();

            return Ok(new { mensaje = "Animal eliminado correctamente" });
        }
    }
}