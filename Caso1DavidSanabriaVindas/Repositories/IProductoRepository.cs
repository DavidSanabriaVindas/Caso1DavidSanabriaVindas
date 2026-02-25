using Caso1DavidSanabriaVindas.Models;

namespace Caso1DavidSanabriaVindas.Repositories
{
    public interface IProductoRepository
    {
        List<Producto> ObtenerTodos();
        Producto? ObtenerPorId(int id);
        void Agregar(Producto producto);
    }
}
