using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventarioRaju.Application.DTOs.ProductosDTO
{
    public class ProductoDTO
    {

        public int Id { get; set; }
        public string Serie { get; set; }
        public string Nombre { get; set; }
        public int MarcaId { get; set; }
        public int CategoriaId { get; set; }
        public int UbicacionId { get; set; }
        public int Medida { get; set; }
        public int Stock { get; set; }
        public bool Status { get; set; }
        public int ProveedorId { get; set; }
    }
}
