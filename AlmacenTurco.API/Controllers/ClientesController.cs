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
    public class ClientesController : ControllerBase
    {
        private readonly AlmacenTurcoContext _context;

        public ClientesController(AlmacenTurcoContext context)
        {
            _context = context;
        }

        // GET: api/clientes
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> ObtenerClientes()
        {
            var clientes = await _context.Clientes.ToListAsync();
            return Ok(clientes);
        }

        // GET: api/clientes/123456
        [HttpGet("{identificacion}")]
        [Authorize]
        public async Task<IActionResult> ObtenerCliente(string identificacion)
        {
            var cliente = await _context.Clientes.FindAsync(identificacion);

            if (cliente == null)
                return NotFound("Cliente no encontrado.");

            return Ok(cliente);
        }

        // POST: api/clientes
        [HttpPost]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> CrearCliente(Cliente cliente)
        {
            if (await _context.Clientes.AnyAsync(
                c => c.Identificacion == cliente.Identificacion))
            {
                return Conflict("El cliente ya existe.");
            }

            _context.Clientes.Add(cliente);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(ObtenerCliente),
                new { identificacion = cliente.Identificacion },
                cliente);
        }

        // PUT: api/clientes/123456
        [HttpPut("{identificacion}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> ActualizarCliente(
            string identificacion, Cliente cliente)
        {
            if (identificacion != cliente.Identificacion)
                return BadRequest("La identificación no coincide.");

            var existente = await _context.Clientes.FindAsync(identificacion);

            if (existente == null)
                return NotFound("Cliente no encontrado.");

            existente.Nombre = cliente.Nombre;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/clientes/123456
        [HttpDelete("{identificacion}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> EliminarCliente(string identificacion)
        {
            var cliente = await _context.Clientes.FindAsync(identificacion);

            if (cliente == null)
                return NotFound("Cliente no encontrado.");

            _context.Clientes.Remove(cliente);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
