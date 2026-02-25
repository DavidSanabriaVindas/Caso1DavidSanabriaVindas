using Caso1DavidSanabriaVindas.Models;

namespace Caso1DavidSanabriaVindas.Services
{
    public interface IFacturaService
    {
        List<Factura> ObtenerTodas();
        Factura? ObtenerPorId(int id);
        bool CrearFactura(string nombreCliente, List<(int ProductoId, int Cantidad)> items);
        byte[] GenerarArchivoTxt(int facturaId);
    }
}
