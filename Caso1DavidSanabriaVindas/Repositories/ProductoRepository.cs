using Caso1DavidSanabriaVindas.Models;
using Caso1DavidSanabriaVindas.Data;

namespace Caso1DavidSanabriaVindas.Repositories
{
    public class ProductoRepository : IProductoRepository
    {
        private readonly AppDbContext _context;

        public ProductoRepository(AppDbContext context)
        {
            _context = context;
        }

        public List<Producto> ObtenerTodos()
            => _context.Productos
                .OrderBy(p => p.Nombre)
                .ToList();

        public Producto? ObtenerPorId(int id)
            => _context.Productos
                .FirstOrDefault(p => p.Id == id);
        public void Agregar(Producto producto)
        {
            _context.Productos.Add(producto);
            _context.SaveChanges();
        }
    }
}
