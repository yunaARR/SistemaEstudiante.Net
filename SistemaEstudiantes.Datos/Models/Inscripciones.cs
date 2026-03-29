using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaEstudiantes.Datos.Models
{
    public class Inscripciones
    {
      

        [Key]
        public int IdInscripcion { get; set; }

        public int IdEstudiantes { get; set; }
       
        //llave foranea

        public int IdGrado { get; set; }

        public DateTime FechaInscripcion { get; set; }
        public int AnoEscolar { get; set; }
        public bool Estado { get; set; }
        [ForeignKey("IdEstudiantes")]
        public virtual  Estudiantes estudiantes { get; set; }

    }
}
