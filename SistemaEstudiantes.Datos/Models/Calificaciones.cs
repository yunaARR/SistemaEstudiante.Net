using System.ComponentModel.DataAnnotations;

namespace SistemaEstudiantes.Datos.Models
{
    public class Calificaciones
    {
        [Key]
        public int IdCalificacion { get; set; }
        //llave foranea
        public int IdInscripcion { get; set; }
        public int IdMateria { get; set; }

        public int Periodo { get; set; }
        public int Nota1 { get; set; }
        public int Nota2 { get; set; }
        public int NotaFinal { get; set; }
    }
}
