using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaEstudiantes.Datos.DTOS
{
    public class EstudiantesDTOS
    {
        [Required(ErrorMessage = "El nombre es obligatorio")]
        public required string Nombre { get; set; }
        [Required(ErrorMessage = "El apellido es obligatorio")]
        public string Apellido { get; set; }
        [Required(ErrorMessage = "La cedula es obligatorio")]
        public string Cedula { get; set; }
        [Required(ErrorMessage = "El Email es obligatorio")]
        public string Email { get; set; }
        
        [Required(ErrorMessage = "El sexo es obligatorio")]
        public string Genero { get; set; }
        [Required(ErrorMessage = "La Direccion es obligatorio")]
        public string Direccion { get; set; }
        [Required(ErrorMessage = "El telefono es obligatorio")]
        public string Telefono { get; set; }
        [Required(ErrorMessage = "El Nombre de Padre o Tutor es obligatorio")]
        public string NombreTutor { get; set; }
        [Required(ErrorMessage = "El Correo de padre o Tutor es obligatorio")]
        public string CorreoTutor { get; set; }
        [Required(ErrorMessage = "La fecha de nacimiento es obligatoria")]
        public DateTime FechaNacimiento { get; set; }

        [Required(ErrorMessage = "La fecha de ingreso es obligatoria")]
        public DateTime FechaIngreso { get; set; }
        public bool Estado { get; set; }
        public string UrlImagen { get; set; }
    }
}
