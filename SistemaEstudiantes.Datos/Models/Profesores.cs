using System.ComponentModel.DataAnnotations;

namespace SistemaEstudiantes.Datos.Models
{
    public class Profesores
    {
        [Key]
        public int IdProfesor { get; set; }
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
