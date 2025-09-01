using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace InventarioRaju.Domain.Entities
{
    public class Ubicacion
    {
        
        public int Id { get; set; }
        public string Codigo { get; set; }
        [Required]
        public string NombreUbicacion { get; set; }

        public ICollection<Producto> Productos { get; set; }


    }
}
