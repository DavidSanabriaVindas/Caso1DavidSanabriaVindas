using Caso1DavidSanabriaVindas.Models;

namespace Caso1DavidSanabriaVindas.Repositories
{
    public interface IFacturaRepository
    {
        List<Factura> ObtenerTodas();
        Factura? ObtenerPorId(int id);
        void Agregar(Factura factura);
    }
}
