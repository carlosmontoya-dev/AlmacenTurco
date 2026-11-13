using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AlmacenTurco.API.DTOs;
using AlmacenTurco.Data.Data;
using AlmacenTurco.Data.Models;

namespace AlmacenTurco.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class FacturasController : ControllerBase
    {
        private readonly AlmacenTurcoContext _context;

        public FacturasController(AlmacenTurcoContext context)
        {
            _context = context;
        }

        // GET: api/facturas
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> ObtenerFacturas()
        {
            var facturas = await _context.Facturas
                .Select(f => new
                {
                    f.IdFactura,
                    f.Fecha,
                    f.IdentificacionCliente,
                    f.Total
                })
                .ToListAsync();

            return Ok(facturas);
        }

        // GET: api/facturas/1
        [HttpGet("{id:int}")]
        [Authorize]
        public async Task<IActionResult> ObtenerFactura(int id)
        {
            var factura = await _context.Facturas
                .Where(f => f.IdFactura == id)
                .Select(f => new
                {
                    f.IdFactura,
                    f.Fecha,
                    f.IdentificacionCliente,
                    f.Total
                })
                .FirstOrDefaultAsync();

            if (factura == null)
                return NotFound("Factura no encontrada.");

            var detalles = await _context.DetalleFacturas
                .Where(d => d.IdFactura == id)
                .Select(d => new
                {
                    d.CodigoArticulo,
                    d.Cantidad,
                    d.Subtotal
                })
                .ToListAsync();

            return Ok(new
            {
                Factura = factura,
                Detalles = detalles
            });
        }

        // POST: api/facturas
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CrearFactura(CrearFacturaDTO dto)
        {
            // 1. Verificar que exista el cliente
            var clienteExiste = await _context.Clientes
                .AnyAsync(c => c.Identificacion == dto.IdentificacionCliente);

            if (!clienteExiste)
                return BadRequest("El cliente no existe.");

            // 2. Agrupar artículos repetidos
            var cantidades = dto.Detalles
                .GroupBy(d => d.CodigoArticulo)
                .Select(g => new
                {
                    CodigoArticulo = g.Key,
                    Cantidad = g.Sum(d => d.Cantidad)
                })
                .ToList();

            var codigos = cantidades
                .Select(x => x.CodigoArticulo)
                .ToList();

            // 3. Iniciar transacción
            await using var transaccion =
                await _context.Database.BeginTransactionAsync();

            // 4. Consultar los artículos
            var articulos = await _context.Articulos
                .Where(a => codigos.Contains(a.Codigo))
                .ToListAsync();

            if (articulos.Count != codigos.Count)
                return BadRequest("Uno o varios artículos no existen.");

            // 5. Verificar existencias
            var articulosPorCodigo = articulos.ToDictionary(a => a.Codigo);

            foreach (var item in cantidades)
            {
                var articulo = articulosPorCodigo[item.CodigoArticulo];

                if (articulo.Stock < item.Cantidad)
                {
                    return BadRequest(
                        $"Stock insuficiente para el artículo {articulo.Nombre}.");
                }
            }

            // 6. Calcular los subtotales y el total
            decimal total = 0;

            foreach (var item in cantidades)
            {
                var articulo = articulosPorCodigo[item.CodigoArticulo];

                total += articulo.Precio * item.Cantidad;
            }

            // 7. Crear la factura
            var factura = new Factura
            {
                Fecha = DateTime.Now,
                IdentificacionCliente = dto.IdentificacionCliente,
                Total = total
            };

            _context.Facturas.Add(factura);

            await _context.SaveChangesAsync();

            // 8. Crear detalles y descontar inventario
            foreach (var item in cantidades)
            {
                var articulo = articulosPorCodigo[item.CodigoArticulo];

                decimal subtotal = articulo.Precio * item.Cantidad;

                var detalle = new DetalleFactura
                {
                    IdFactura = factura.IdFactura,
                    CodigoArticulo = articulo.Codigo,
                    Cantidad = item.Cantidad,
                    Subtotal = subtotal
                };

                _context.DetalleFacturas.Add(detalle);

                articulo.Stock -= item.Cantidad;
            }

            // 9. Guardar cambios y confirmar transacción
            await _context.SaveChangesAsync();

            await transaccion.CommitAsync();

            return CreatedAtAction(
                nameof(ObtenerFactura),
                new { id = factura.IdFactura },
                new
                {
                    factura.IdFactura,
                    factura.Fecha,
                    factura.IdentificacionCliente,
                    factura.Total
                });
        }
    }
}

