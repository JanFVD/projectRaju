
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace InventarioRaju.Domain.Entities
{
    public class Usuario
    {
        public int Id { get; set; }

        [MaxLength(50)]
        [Required]
        public string Nombre { get; set; }

        [MaxLength(20)]
        [Required]
        public string Correo { get; set; }

        [MaxLength(8)]
        public string  Contraseña { get; set; }
        public string Rol { get; set; }

        public bool Status { get; set; }

        [ForeignKey("Empleado")]
        public int EmpleadoId { get; set; }


        public virtual Empleado Empleado { get; set; }

        public ICollection<Movimiento> Movimientos { get; set; }
    }
}
