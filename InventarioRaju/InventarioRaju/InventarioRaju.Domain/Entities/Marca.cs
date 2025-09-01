using System.ComponentModel.DataAnnotations;

namespace InventarioRaju.Domain.Entities
{
    public class Marca
    {
        public int Id { get; set; }
        [Required]
        public string Nombre { get; set; }
        

        public virtual ICollection<Producto> Productos { get; set; }
       



    }
}
