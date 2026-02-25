using Caso1DavidSanabriaVindas.Data;
using Caso1DavidSanabriaVindas.Models;
using Microsoft.EntityFrameworkCore;
namespace Caso1DavidSanabriaVindas.Repositories
{
    public class FacturaRepository : IFacturaRepository
    {
        private readonly AppDbContext _context;
        public FacturaRepository(AppDbContext context)
        {
            _context = context;
        }
        public List<Factura> ObtenerTodas()
            => _context.Facturas
                .Include(f => f.Detalles)
                .OrderByDescending(f => f.Fecha)
                .ToList();
        public Factura? ObtenerPorId(int id)
            => _context.Facturas
                .Include(f => f.Detalles)
                .FirstOrDefault(f => f.Id == id);
        public void Agregar(Factura factura)
        {
            _context.Facturas.Add(factura);
            _context.SaveChanges();
        }
    
    }
}
