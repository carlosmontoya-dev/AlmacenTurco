using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AlmacenTurco.Data.Data;
using AlmacenTurco.Data.Models;

namespace AlmacenTurco.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ArticulosController : ControllerBase
    {
        private readonly AlmacenTurcoContext _context;

        public ArticulosController(AlmacenTurcoContext context)
        {
            _context = context;
        }

        // GET: api/articulos
        [HttpGet]
        public async Task<IActionResult> ObtenerArticulos()
        {
            var articulos = await _context.Articulos.ToListAsync();
            return Ok(articulos);
        }

        // GET: api/articulos/ABC123
        [HttpGet("{codigo}")]
        public async Task<IActionResult> ObtenerArticulo(string codigo)
        {
            var articulo = await _context.Articulos.FindAsync(codigo);

            if (articulo == null)
                return NotFound("Artículo no encontrado.");

            return Ok(articulo);
        }

        // POST: api/articulos
        [HttpPost]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> CrearArticulo(Articulo articulo)
        {
            _context.Articulos.Add(articulo);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(ObtenerArticulo),
                new { codigo = articulo.Codigo },
                articulo);
        }

        // PUT: api/articulos/ABC123
        [HttpPut("{codigo}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> ActualizarArticulo(
            string codigo, Articulo articulo)
        {
            if (codigo != articulo.Codigo)
                return BadRequest("El código no coincide.");

            var existe = await _context.Articulos.FindAsync(codigo);

            if (existe == null)
                return NotFound("Artículo no encontrado.");

            existe.Nombre = articulo.Nombre;
            existe.Precio = articulo.Precio;
            existe.Stock = articulo.Stock;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/articulos/ABC123
        [HttpDelete("{codigo}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> EliminarArticulo(string codigo)
        {
            var articulo = await _context.Articulos.FindAsync(codigo);

            if (articulo == null)
                return NotFound("Artículo no encontrado.");

            _context.Articulos.Remove(articulo);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}

