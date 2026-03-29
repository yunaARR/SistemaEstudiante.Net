using Microsoft.AspNetCore.Mvc.Rendering;
using SistemaEstudiantes.Datos.Models;
using System.Collections.Generic;

namespace SistemaEstudiantes.Datos.ViewModels
{
    public class CursosVM
    {
        public Cursos Cursos { get; set; }

        public IEnumerable<SelectListItem> Listadeprofesores { get; set; }
    }
}