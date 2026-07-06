using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TIENDA_TEST_ADRI.Data;
using TIENDA_TEST_ADRI.Models;

namespace TIENDA_TEST_ADRI.Controllers
{
    [Authorize]
    public class VentasController : Controller
    {
        private readonly TiendaDbContext _context;

        public VentasController(TiendaDbContext context)
        {
            _context = context;
        }

        // GET: /Ventas
        public async Task<IActionResult> Index()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var isAdmin = User.IsInRole("Admin");

            var query = _context.Ventas
                .Include(v => v.Producto)
                .Include(v => v.Usuario)
                .AsQueryable();

            if (!isAdmin)
                query = query.Where(v => v.UsuarioId == userId);

            var ventas = await query.OrderByDescending(v => v.FechaVenta).ToListAsync();
            return View(ventas);
        }

        // POST: /Ventas/Comprar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Comprar(int productoId, int cantidad)
        {
            var producto = await _context.Productos.FindAsync(productoId);
            if (producto == null || !producto.Activo)
            {
                TempData["Error"] = "Producto no encontrado.";
                return RedirectToAction("Index", "Productos");
            }

            if (cantidad <= 0)
            {
                TempData["Error"] = "La cantidad debe ser mayor a 0.";
                return RedirectToAction("Detalle", "Productos", new { id = productoId });
            }

            if (producto.Stock < cantidad)
            {
                TempData["Error"] = "No hay suficiente stock disponible.";
                return RedirectToAction("Detalle", "Productos", new { id = productoId });
            }

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var venta = new Venta
            {
                ProductoId = productoId,
                UsuarioId = userId,
                Cantidad = cantidad,
                Total = producto.Precio * cantidad,
                FechaVenta = DateTime.Now
            };

            producto.Stock -= cantidad;
            _context.Ventas.Add(venta);
            await _context.SaveChangesAsync();

            TempData["Mensaje"] = $"Compra realizada exitosamente. Total: ${venta.Total:N0}";
            return RedirectToAction("Index");
        }
    }
}
