using Caso1DavidSanabriaVindas.Models;
using Caso1DavidSanabriaVindas.Repositories;
using System.Reflection.Metadata.Ecma335;

namespace Caso1DavidSanabriaVindas.Services
{
    public class ProductoService : IProductoService
    {
        private readonly IProductoRepository _repository;

        public ProductoService(IProductoRepository repository)
        {
            _repository = repository;
        }

        public List<Producto> ObtenerTodos() 
            => _repository.ObtenerTodos();
        public Producto? ObtenerPorId(int id) 
            => _repository.ObtenerPorId(id);
        public bool Agregar(Producto producto)
        { 
            _repository.Agregar(producto);
            return true;
        }

    }
}