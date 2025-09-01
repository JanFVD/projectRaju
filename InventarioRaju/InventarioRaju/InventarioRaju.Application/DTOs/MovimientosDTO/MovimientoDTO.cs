using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventarioRaju.Application.DTOs.MovimientosDTO
{
    public class MovimientoDTO
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public string TipoMovimiento { get; set; }
        public int UsuarioId { get; set; }
        public string Serie { get; set; }
        public int ProductoId { get; set; }
        public decimal Cantidad { get; set; }
        public int UbicacionId { get; set; }
        public decimal Precio { get; set; }
    }
}
