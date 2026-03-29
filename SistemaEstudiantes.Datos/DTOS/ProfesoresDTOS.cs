using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaEstudiantes.Datos.DTOS
{
    public class ProfesoresDTOS
    {
        [Key]
       
        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string Nombre { get; set; }
        [Required(ErrorMessage = "El apellido es obligatorio")]
        public string Apellido { get; set; }
        [Required(ErrorMessage = "La Especialidad es obligatorio")]
        public string Especialidad { get; set; }
        [Required(ErrorMessage = "El telefono es obligatorio")]
        public string Telefono { get; set; }
        [Required(ErrorMessage = "El Correo es obligatorio")]
        public string correo { get; set; }
        [Required(ErrorMessage = "La Direccion es obligatorio")]
        public string Direccion { get; set; }
        public DateTime FechaContratacion { get; set; }
        public bool Estado { get; set; }



    }
}
