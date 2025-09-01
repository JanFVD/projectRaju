
using System.ComponentModel.DataAnnotations;


namespace InventarioRaju.Domain.Entities
{
    public class Categoria
    {
        
        public int Id { get; set; }
        [Required]
        public string Nombre { get; set; }
        [Required]
        public string Descripcion { get; set; }
        public bool Status { get; set; }


        public virtual ICollection<Producto> Productos { get; set; }
        




    }
}
