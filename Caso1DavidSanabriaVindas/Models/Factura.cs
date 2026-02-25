using System.ComponentModel.DataAnnotations;

namespace Caso1DavidSanabriaVindas.Models
{
    public class Factura
    {
         [Key]
         public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del cliente es obligatorio.")]
        public string NombreCliente { get; set; }

        [Required(ErrorMessage = "La de la factura es obligatoria.")]
        public DateTime Fecha { get; set; }

        public decimal Subtotal { get; set; }

        public decimal Impuesto { get; set; }

        public decimal Total { get; set; }
        public List<DetalleFactura> Detalles { get; set; } = new();

    }
}
