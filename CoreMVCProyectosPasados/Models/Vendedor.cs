using System.ComponentModel.DataAnnotations;

namespace CoreMVCProyectosPasados.Models
{
    public class Vendedor
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; }

        public virtual ICollection<Venta> Ventas { get; set; } = new List<Venta>();
    }
}
