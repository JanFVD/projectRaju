using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace InventarioRaju.Domain.Entities
{
    public class Movimiento
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public DateTime Fecha { get; set; }
        [Required]
        public string TipoMovimiento { get; set; }

        [ForeignKey("Usuario")]
        public int UsuarioId { get; set; }
        [Required]

        public string Serie { get; set; }
        [ForeignKey("Producto")]
        public int ProductoId { get; set; }
        [Required]

        public decimal Cantidad { get; set; }
        public decimal Precio { get; set; }
        


        public virtual Usuario Usuario { get; set; }
        public virtual Producto Producto { get; set; }
       

        

    }
}
