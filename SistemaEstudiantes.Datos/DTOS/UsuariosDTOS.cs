using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaEstudiantes.Datos.DTOS
{
    public class UsuariosDTOS
    {
        [Required(ErrorMessage = "El Nombre del Usuario es obligatorio")]

        public string NombreUsuario { get; set; }
        [Required(ErrorMessage = "La Clave es obligatorio")]


        public string ClaveHash { get; set; }
        [Required(ErrorMessage = "El Email es obligatorio")]


        public string Email { get; set; }
        [Required(ErrorMessage = "El telefono es obligatorio")]

        public string Telefono { get; set; }
        public DateTime FechaCreacion { get; set; }
        public bool Estado { get; set; }
    }
}
