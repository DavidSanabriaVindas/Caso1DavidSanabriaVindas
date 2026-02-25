using System.ComponentModel.DataAnnotations;
namespace Caso1DavidSanabriaVindas.Models
{
    public class Producto 
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del producto es obligatorio.")]
        public string Nombre { get; set; }

        [Required]
        [Range(0.01, 1000000000, ErrorMessage = "El precio debe ser mayor a 0")]
        public decimal Precio { get; set; }

        public List<DetalleFactura> DetallesFactura { get; set; } = new();
    }
}
