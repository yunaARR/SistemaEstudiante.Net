using System.ComponentModel.DataAnnotations;

namespace SistemaEstudiantes.Datos.Models
{
    public class      Estudiantes
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string Nombre { get; set; }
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

        public DateTime FechaIngreso { get; set; }

        public bool Estado { get; set; }
        public string? UrlImagen { get; set; }
        
        public List<Inscripciones> Inscripciones { get; set; }

        public List<Representantes> representantes { get; set; }


    }
}
