using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TIENDA_TEST_ADRI.Data;
using TIENDA_TEST_ADRI.Models;

namespace TIENDA_TEST_ADRI.Controllers
{
    [Authorize]
    public class ProductosController : Controller
    {
        private readonly TiendaDbContext _context;

        public ProductosController(TiendaDbContext context)
        {
            _context = context;
        }

        // GET: /Productos
        public async Task<IActionResult> Index(string? buscar, string? categoria)
        {
            var query = _context.Productos.Where(p => p.Activo);

            if (!string.IsNullOrEmpty(buscar))
                query = query.Where(p => p.Nombre.Contains(buscar) || (p.Descripcion != null && p.Descripcion.Contains(buscar)));

            if (!string.IsNullOrEmpty(categoria))
                query = query.Where(p => p.Categoria == categoria);

            ViewBag.Categorias = await _context.Productos
                .Where(p => p.Activo && p.Categoria != null)
                .Select(p => p.Categoria!)
                .Distinct()
                .ToListAsync();

            ViewBag.BuscarActual = buscar;
            ViewBag.CategoriaActual = categoria;

            var productos = await query.OrderBy(p => p.Nombre).ToListAsync();
            return View(productos);
        }

        // GET: /Productos/Detalle/5
        public async Task<IActionResult> Detalle(int id)
        {
            var producto = await _context.Productos.FindAsync(id);
            if (producto == null || !producto.Activo)
                return NotFound();
            return View(producto);
        }

        // GET: /Productos/Crear (solo Admin)
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Crear()
        {
            return View();
        }

        // POST: /Productos/Crear
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(Producto producto)
        {
            if (!ModelState.IsValid)
                return View(producto);

            producto.FechaCreacion = DateTime.Now;
            _context.Productos.Add(producto);
            await _context.SaveChangesAsync();

            TempData["Mensaje"] = "Producto creado exitosamente.";
            return RedirectToAction("Index");
        }

        // GET: /Productos/Editar/5 (solo Admin)
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            var producto = await _context.Productos.FindAsync(id);
            if (producto == null)
                return NotFound();
            return View(producto);
        }

        // POST: /Productos/Editar/5
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, Producto producto)
        {
            if (id != producto.Id)
                return NotFound();

            if (!ModelState.IsValid)
                return View(producto);

            _context.Productos.Update(producto);
            await _context.SaveChangesAsync();

            TempData["Mensaje"] = "Producto actualizado exitosamente.";
            return RedirectToAction("Index");
        }

        // POST: /Productos/Eliminar/5 (solo Admin)
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int id)
        {
            var producto = await _context.Productos.FindAsync(id);
            if (producto == null)
                return NotFound();

            producto.Activo = false; // Soft delete
            await _context.SaveChangesAsync();

            TempData["Mensaje"] = "Producto eliminado exitosamente.";
            return RedirectToAction("Index");
        }
    }
}
