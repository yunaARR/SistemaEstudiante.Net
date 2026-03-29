using System.ComponentModel.DataAnnotations;

namespace SistemaEstudiantes.Datos.Models
{
    public class Asistencias
    {
        [Key]
        public int IdAsistencia { get; set; }

        //llave foraneas
        public int IdInscripcion { get; set; }
        public int IdMateria { get; set; }


        public DateTime Fecha { get; set; }
        public bool Estado { get; set; }
        public string Justificacion { get; set; }
    }
}
