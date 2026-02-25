using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Caso1DavidSanabriaVindas.Models
{
    public class DetalleFactura
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey(nameof(Producto))]
        public int ProductoId { get; set; }
        public Producto? Producto { get; set; }

        [ForeignKey(nameof(Factura))]
        public int FacturaId { get; set; }
        public Factura? Factura { get; set; }

        [Required(ErrorMessage = "El nombre del producto es obligatorio")]
        public string NombreProducto { get; set; }

        [Required]
        [Range(1, 1000000000, ErrorMessage = "La cantidad debe ser mayor a 0")]
        public int Cantidad { get; set; }

        [Required]
        [Range(1, 1000000000, ErrorMessage = "El precio unitario debe ser mayor a 0")]
        public decimal PrecioUnitario { get; set; }
    }
}
