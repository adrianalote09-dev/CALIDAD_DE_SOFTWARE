using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TIENDA_TEST_ADRI.Data;
using TIENDA_TEST_ADRI.Models;

namespace TIENDA_TEST_ADRI.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductosApiController : ControllerBase
    {
        private readonly TiendaDbContext _context;

        public ProductosApiController(TiendaDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// GET /api/ProductosApi
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? buscar, [FromQuery] string? categoria)
        {
            var query = _context.Productos.Where(p => p.Activo);

            if (!string.IsNullOrEmpty(buscar))
                query = query.Where(p => p.Nombre.Contains(buscar) || (p.Descripcion != null && p.Descripcion.Contains(buscar)));

            if (!string.IsNullOrEmpty(categoria))
                query = query.Where(p => p.Categoria == categoria);

            var productos = await query.OrderBy(p => p.Nombre).ToListAsync();

            return Ok(new { success = true, total = productos.Count, productos });
        }

        /// <summary>
        /// GET /api/ProductosApi/5
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var producto = await _context.Productos.FindAsync(id);

            if (producto == null || !producto.Activo)
                return NotFound(new { success = false, message = "Producto no encontrado." });

            return Ok(new { success = true, producto });
        }

        /// <summary>
        /// POST /api/ProductosApi
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ProductoApiRequest request)
        {
            if (string.IsNullOrEmpty(request.Nombre))
                return BadRequest(new { success = false, message = "El nombre del producto es obligatorio." });

            if (request.Precio <= 0)
                return BadRequest(new { success = false, message = "El precio debe ser mayor a 0." });

            var producto = new Producto
            {
                Nombre = request.Nombre,
                Descripcion = request.Descripcion,
                Precio = request.Precio,
                Stock = request.Stock,
                Categoria = request.Categoria,
                FechaCreacion = DateTime.Now,
                Activo = true
            };

            _context.Productos.Add(producto);
            await _context.SaveChangesAsync();

            return Created("", new { success = true, message = "Producto creado.", producto });
        }

        /// <summary>
        /// PUT /api/ProductosApi/5
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ProductoApiRequest request)
        {
            var producto = await _context.Productos.FindAsync(id);
            if (producto == null || !producto.Activo)
                return NotFound(new { success = false, message = "Producto no encontrado." });

            if (string.IsNullOrEmpty(request.Nombre))
                return BadRequest(new { success = false, message = "El nombre es obligatorio." });

            producto.Nombre = request.Nombre;
            producto.Descripcion = request.Descripcion;
            producto.Precio = request.Precio;
            producto.Stock = request.Stock;
            producto.Categoria = request.Categoria;

            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "Producto actualizado.", producto });
        }

        /// <summary>
        /// DELETE /api/ProductosApi/5
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var producto = await _context.Productos.FindAsync(id);
            if (producto == null || !producto.Activo)
                return NotFound(new { success = false, message = "Producto no encontrado." });

            producto.Activo = false;
            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "Producto eliminado." });
        }
    }

    public class ProductoApiRequest
    {
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public string? Categoria { get; set; }
    }
}
