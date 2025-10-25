using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CoreMVCProyectosPasados.Models
{
    public class Venta
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int VendedorId { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal MontoVenta { get; set; }

        [Required]
        [Column(TypeName = "timestamp with time zone")]  
        public DateTime FechaVenta { get; set; }

        [ForeignKey("VendedorId")]
        public virtual Vendedor Vendedor { get; set; }
    }
}