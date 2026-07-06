using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TIENDA_TEST_ADRI.Data;

namespace TIENDA_TEST_ADRI.Controllers
{
    public class HomeController : Controller
    {
        private readonly TiendaDbContext _context;

        public HomeController(TiendaDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.TotalProductos = await _context.Productos.CountAsync(p => p.Activo);
            ViewBag.TotalVentas = await _context.Ventas.CountAsync();
            ViewBag.TotalUsuarios = await _context.Usuarios.CountAsync();
            return View();
        }
    }
}
