using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventarioRaju.Domain.Entities
{
    public class Producto
    {
        
        public int Id { get; set; }
        [Required]
        [MaxLength(50)]
        public string Serie { get; set; }
        [Required]
        [MaxLength(300)]
        public string Nombre { get; set; }
        [Required]
        [ForeignKey("Marca")]
        public int MarcaId { get; set; }
        [Required]
        [ForeignKey("Categoria")]
        public int CategoriaId { get; set; }
        [Required]
        [ForeignKey("Ubicacion")]
        public int UbicacionId { get; set; }
        [Required]
        public int Medida { get; set; }

        public int Stock { get; set; }

        public bool Status { get; set; }

        [ForeignKey("Proveedor")]
        public int ProveedorId { get; set; }




        public virtual Marca Marca { get; set; }
        public virtual Categoria Categoria { get; set; }
        public virtual Ubicacion Ubicacion { get; set; }
        public virtual Proveedor Proveedor { get; set; }

        public virtual ICollection<Movimiento> Movimientos { get; set; }








    }
}
