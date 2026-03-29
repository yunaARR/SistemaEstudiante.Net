using Microsoft.AspNetCore.Mvc.Rendering;
using SistemaEstudiantes.Datos.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaEstudiantes.Datos.ViewModels
{
    public class RepresentantesVM
    {
        
        public Representantes Representante { get; set; } 
        public IEnumerable<SelectListItem> ListaDeRepresentantes { get; set; }


    }
}
