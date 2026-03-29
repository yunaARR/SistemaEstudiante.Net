using System.ComponentModel.DataAnnotations;

namespace SistemaEstudiantes.Datos.Models
{
    public class Materias
    {
        [Key]
        public int IdMateria { get; set; }
        [Required(ErrorMessage = "El Nombre de la materia es obligatorio")]
        public string Nombre { get; set; }
        [Required(ErrorMessage = "La descripcion es obligatorio")]
        public string Descripcion { get; set; }

        public bool Estado { get; set; }

    }
}
