using Caso1DavidSanabriaVindas.Models;
using Caso1DavidSanabriaVindas.Services;
using Microsoft.AspNetCore.Mvc;

namespace Caso1DavidSanabriaVindas.Controllers
{
    [Route("producto")]
    public class ProductoController : Controller
    {
        private readonly IProductoService _productoService;

        public ProductoController(IProductoService productoService)
        {
            _productoService = productoService;
        }

        [HttpGet("")]
        public IActionResult Index()
        {
            var productos = _productoService.ObtenerTodos();
            return View(productos);
        }

        [HttpGet("crear")]
        public IActionResult Crear()
        {
            return View(new Producto());
        }

        [HttpPost("crear")]
        public IActionResult Crear(Producto producto)
        {
            if (!ModelState.IsValid)
                return View(producto);

            _productoService.Agregar(producto);
            return RedirectToAction("Index");
        }
    }
}