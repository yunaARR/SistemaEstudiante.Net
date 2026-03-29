using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaEstudiantes.Datos.DTOS
{
    public class MateriasDTOS
    {
          
            [Required(ErrorMessage = "El Nombre de la materia es obligatorio")]
            public string Nombre { get; set; }
            [Required(ErrorMessage = "La descripcion es obligatorio")]
            public string Descripcion { get; set; }

            public bool Estado { get; set; }

        
    }

}
