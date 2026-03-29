using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaEstudiantes.Datos.DTOS
{
    public class AsistenciasDTOS
    {


        //llave foraneas
        public int IdInscripcion { get; set; }
        public int IdMateria { get; set; }


        public DateTime Fecha { get; set; }
        public bool Estado { get; set; }
        public string Justificacion { get; set; }
    }
}
