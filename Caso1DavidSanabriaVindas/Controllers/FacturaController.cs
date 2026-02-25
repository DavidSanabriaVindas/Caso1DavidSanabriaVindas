using Caso1DavidSanabriaVindas.Services;
using Microsoft.AspNetCore.Mvc;

namespace Caso1DavidSanabriaVindas.Controllers
{
    [Route("factura")]
    public class FacturaController : Controller
    {
        private readonly IFacturaService _facturaService;
        private readonly IProductoService _productoService;

        public FacturaController(IFacturaService facturaService, IProductoService productoService)
        {
            _facturaService = facturaService;
            _productoService = productoService;
        }

        [HttpGet("")]
        public IActionResult Index()
        {
            var facturas = _facturaService.ObtenerTodas();
            return View(facturas);
        }

        [HttpGet("agregar")]
        public IActionResult Agregar()
        {
            var productos = _productoService.ObtenerTodos();
            return View(productos);
        }

        [HttpPost("agregar")]
        public IActionResult Agregar(string NombreCliente, List<int> ProductoIds, List<int> Cantidades)
        {
            

            if (!ModelState.IsValid)
            {
                var productos = _productoService.ObtenerTodos();
                return View(productos);
            }

            var items = new List<(int ProductoId, int Cantidad)>();
            for (int i = 0; i < ProductoIds.Count; i++)
            {
                items.Add((ProductoIds[i], Cantidades[i]));
            }

            _facturaService.CrearFactura(NombreCliente, items);
            return RedirectToAction("Index");
        }

        [HttpGet("descargar/{id:int}")]
        public IActionResult Descargar(int id)
        {
            var bytes = _facturaService.GenerarArchivoTxt(id);
            if (bytes.Length == 0)
                return NotFound();

            return File(bytes, "text/plain", "Factura_{id}.txt");
        }
    }
}