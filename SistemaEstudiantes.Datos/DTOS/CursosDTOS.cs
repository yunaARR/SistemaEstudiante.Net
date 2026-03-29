using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaEstudiantes.Datos.DTOS
{
    public class CursosDTOS
    {

        [Required(ErrorMessage = "El Nombre del curso es obligatorio")]
        public string NombreGrado { get; set; }
        [Required(ErrorMessage = "El Nivel del curso es obligatorio")]
        public string Nivel { get; set; }

        //llave foranea
        public int IdProfesorGuia { get; set; }

        public string AnoEscolar { get; set; }


    }
}
