using SistemaEstudiantes.Datos.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaEstudiantes.Datos.ViewModels
{
    public class EverytingVM
    {
        public Estudiantes estudiantes {  get; set; }

        public Profesores profesores { get; set; }

        public Cursos cursos { get; set; }

        public Materias materias { get; set; }

        public Sliders sliders { get; set; }    



    }
}
