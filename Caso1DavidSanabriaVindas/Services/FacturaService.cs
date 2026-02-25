using Caso1DavidSanabriaVindas.Models;
using Caso1DavidSanabriaVindas.Repositories;
using System.Text;

namespace Caso1DavidSanabriaVindas.Services
{
    public class FacturaService : IFacturaService
    {
        private readonly IFacturaRepository _repository;
        private readonly IProductoRepository _productoRepository;

        public FacturaService(IFacturaRepository repository, IProductoRepository productoRepository)
        {
            _repository = repository;
            _productoRepository = productoRepository;
        }

        public List<Factura> ObtenerTodas() 
            => _repository.ObtenerTodas();
        public Factura? ObtenerPorId(int id) 
            => _repository.ObtenerPorId(id);

        public bool CrearFactura(string nombreCliente, List<(int ProductoId, int Cantidad)> items)
        {
            var factura = new Factura
            {
                NombreCliente = nombreCliente,
                Fecha = DateTime.Now
            };

            foreach (var item in items)
            {
                var producto = _productoRepository.ObtenerPorId(item.ProductoId);

                if (producto != null && item.Cantidad > 0)
                {
                    factura.Detalles.Add(new DetalleFactura
                    {
                        ProductoId = producto.Id,
                        NombreProducto = producto.Nombre,
                        Cantidad = item.Cantidad,
                        PrecioUnitario = producto.Precio
                    });
                }
            }

                decimal subtotal = 0;

                   foreach (var detalle in factura.Detalles)
                {
                    subtotal += detalle.Cantidad * detalle.PrecioUnitario;
                }

                factura.Subtotal = subtotal;
                factura.Impuesto = factura.Subtotal * 0.13m;
                factura.Total = factura.Subtotal + factura.Impuesto;

                _repository.Agregar(factura);
                return true;
        }

        public byte[] GenerarArchivoTxt(int facturaId)
        {
            var factura = _repository.ObtenerPorId(facturaId);

            string texto = "FACTURA\n\n";
            texto = texto + "Cliente: " + factura.NombreCliente + "\n";
            texto = texto + "Fecha: " + factura.Fecha + "\n\n";
            texto = texto + "DETALLE\n";

            foreach (var det in factura.Detalles)
            {
                texto = texto + "Producto: " + det.NombreProducto +
                        " Cantidad: " + det.Cantidad +
                        " Precio: " + det.PrecioUnitario + "\n";
            }

            texto = texto + "Subtotal: " + factura.Subtotal + "\n";
            texto = texto + "Impuesto: " + factura.Impuesto + "\n";
            texto = texto + "Total: " + factura.Total + "\n";

            byte[] archivo = Encoding.UTF8.GetBytes(texto);
            return archivo;
        }
    }
}
