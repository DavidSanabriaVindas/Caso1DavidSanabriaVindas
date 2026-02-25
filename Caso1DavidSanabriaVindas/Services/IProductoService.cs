using Caso1DavidSanabriaVindas.Models;

namespace Caso1DavidSanabriaVindas.Services
{
    public interface IProductoService
    {
        List<Producto> ObtenerTodos();
        Producto? ObtenerPorId(int id);
        bool Agregar(Producto producto);
    }
}
