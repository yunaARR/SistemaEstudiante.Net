using System.ComponentModel.DataAnnotations;

namespace SistemaEstudiantes.Datos.Models
{
    public class Usuarios
    {
        [Key]
        public int IdUsuario { get; set; }
            [Required(ErrorMessage = "El Nombre del Usuario es obligatorio")]

        public string NombreUsuario { get; set; }
        [Required(ErrorMessage = "La Clave es obligatorio")]


        public string ClaveHash { get; set; }
        [Required(ErrorMessage = "El Email es obligatorio")]


        public string Email { get; set; }
        [Required(ErrorMessage = "El telefono es obligatorio")]

        public string Telefono { get; set; }
        public DateTime FechaCreacion { get; set; }
        public bool Estado {  get; set; }
    }
}
