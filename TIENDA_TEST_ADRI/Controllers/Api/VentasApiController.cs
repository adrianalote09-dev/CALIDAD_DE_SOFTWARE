using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TIENDA_TEST_ADRI.Data;
using TIENDA_TEST_ADRI.Models;

namespace TIENDA_TEST_ADRI.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class VentasApiController : ControllerBase
    {
        private readonly TiendaDbContext _context;

        public VentasApiController(TiendaDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// GET /api/VentasApi
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var ventas = await _context.Ventas
                .Include(v => v.Producto)
                .Include(v => v.Usuario)
                .OrderByDescending(v => v.FechaVenta)
                .Select(v => new
                {
                    v.Id,
                    Producto = v.Producto!.Nombre,
                    Comprador = v.Usuario!.Nombre,
                    v.Cantidad,
                    v.Total,
                    Fecha = v.FechaVenta.ToString("dd/MM/yyyy HH:mm")
                })
                .ToListAsync();

            return Ok(new { success = true, total = ventas.Count, ventas });
        }

        /// <summary>
        /// POST /api/VentasApi/comprar
        /// </summary>
        [HttpPost("comprar")]
        public async Task<IActionResult> Comprar([FromBody] CompraApiRequest request)
        {
            if (request.Cantidad <= 0)
                return BadRequest(new { success = false, message = "La cantidad debe ser mayor a 0." });

            var producto = await _context.Productos.FindAsync(request.ProductoId);
            if (producto == null || !producto.Activo)
                return NotFound(new { success = false, message = "Producto no encontrado." });

            if (producto.Stock < request.Cantidad)
                return BadRequest(new { success = false, message = $"Stock insuficiente. Disponible: {producto.Stock}" });

            var usuario = await _context.Usuarios.FindAsync(request.UsuarioId);
            if (usuario == null)
                return NotFound(new { success = false, message = "Usuario no encontrado." });

            var venta = new Venta
            {
                ProductoId = request.ProductoId,
                UsuarioId = request.UsuarioId,
                Cantidad = request.Cantidad,
                Total = producto.Precio * request.Cantidad,
                FechaVenta = DateTime.Now
            };

            producto.Stock -= request.Cantidad;
            _context.Ventas.Add(venta);
            await _context.SaveChangesAsync();

            return Created("", new
            {
                success = true,
                message = "Compra realizada exitosamente.",
                venta = new
                {
                    venta.Id,
                    Producto = producto.Nombre,
                    Comprador = usuario.Nombre,
                    venta.Cantidad,
                    venta.Total,
                    venta.FechaVenta
                }
            });
        }
    }

    public class CompraApiRequest
    {
        public int ProductoId { get; set; }
        public int UsuarioId { get; set; }
        public int Cantidad { get; set; }
    }
}
