
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace InventarioRaju.Domain.Entities
{
    public class Empleado
    {
      
        public int Id { get; set; }
        [Required]
        public string Nombre { get; set; }
        public string Apellidos { get; set; }
        [MaxLength(20)]
        [Required]
        public string Telefono { get; set; }
        [Required]
        public string TipoEmpleado { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime? FechaSalida{ get; set; }
        public bool Status { get; set; }



        public virtual Usuario Usuario { get; set; }
        


    }
}
