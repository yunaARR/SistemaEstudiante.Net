  using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaEstudiantes.Datos.DTOS
{
    public class RepresentantesDTOS
    {
        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string Nombre { get; set; }
        [Required(ErrorMessage = "El Apellido es obligatorio")]
        public string Apellido { get; set; }
        [Required(ErrorMessage = "La Cedula es obligatorio")]
        public string Cedula { get; set; }
        [Required(ErrorMessage = "El telefono es obligatorio")]
        public string Telefono { get; set; }
        [Required(ErrorMessage = "El Email es obligatorio")]
        public string Email { get; set; }
        [Required(ErrorMessage = "La direccion telefono es obligatorio")]
        public string Direccion { get; set; }
        [Required(ErrorMessage = "La relacion con el Estudiante es obligatorio")]
        public string RelacionConEstudiante { get; set; }

        public DateTime FechaIngresoSistema { get; set; }
    }
}
