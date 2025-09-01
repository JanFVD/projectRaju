using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventarioRaju.Application.DTOs.EmpleadosDTO
{
    public class EmpleadoDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Apellidos { get; set; }
        public string Telefono { get; set; }
        public string TipoEmpleado { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime? FechaSalida { get; set; }
        public bool Status { get; set; }

    }
}
