using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace InventarioRaju.Domain.Entities
{
    public class Proveedor
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(200)]
        public string Nombre { get; set; }
        [MaxLength(20)]
        public string Telefono { get; set; }
        [MaxLength(100)]
        public string Correo { get; set; }
        [MaxLength(300)]
        public string Direccion { get; set; }
        public bool Status { get; set; }

        public ICollection<Producto> Productos { get; set; }
    }
}
