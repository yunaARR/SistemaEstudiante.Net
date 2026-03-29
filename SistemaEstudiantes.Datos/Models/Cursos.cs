using System.ComponentModel.DataAnnotations;

namespace SistemaEstudiantes.Datos.Models
{
    public class Cursos
    {
        [Key]
        public int IdGrado { get; set; }
        [Required(ErrorMessage = "El Nombre del curso es obligatorio")]
        public string NombreGrado { get; set; }
        [Required(ErrorMessage = "El Nivel del curso es obligatorio")]
        public string Nivel { get; set; }

       
        //llave foranea
        public int IdProfesorGuia { get; set; }


    }
}
