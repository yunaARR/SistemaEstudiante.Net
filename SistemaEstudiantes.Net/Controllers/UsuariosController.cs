using Microsoft.AspNetCore.Mvc;
using SistemaEstudiantes.Datos.Core.Interfaces;
using SistemaEstudiantes.Datos.DTOS;
using SistemaEstudiantes.Datos.Models;

namespace SistemaEstudiantes.Net.Project.Admins.Controllers
{
 
    public class UsuariosController : Controller
    {

        private readonly IEstudiantesUoW _repositorio;
        public UsuariosController(IEstudiantesUoW repositorio)
        {
            _repositorio = repositorio;
        }


        //[HttpGet]

        //public IActionResult Index()
        //{
        //    return View();
        //}
        //

        [HttpGet]
        public IActionResult Sesion(int id)
        {

            var Sesion = _repositorio.Usuarios.Buscar(t => t.IdUsuario == id).FirstOrDefault();

            if (id == null)
                return NotFound();

            return View(Sesion);
           

        }



        [HttpPost]
        public IActionResult Sesion(UsuariosDTOS usuarios)
        {
            if (!ModelState.IsValid)
                return View(usuarios);

            var usuario = _repositorio.Usuarios
                .Buscar(u => u.Email == usuarios.Email
                          && u.ClaveHash == usuarios.ClaveHash)
                .FirstOrDefault();

            if (usuario == null)
            {
                ModelState.AddModelError("", "Credenciales incorrectas");
                return View(usuarios);
            }

            return RedirectToAction("Index", "Home");
        }
         


        [HttpGet]
        public IActionResult Create()
        {


            return View();
        }

        
        [HttpPost]
    
        public IActionResult Create(UsuariosDTOS usuariosRol)
        {
            var klk =  new Usuarios()
            {
               NombreUsuario= usuariosRol.NombreUsuario,
               ClaveHash= usuariosRol.ClaveHash,
               Email= usuariosRol.Email,
               FechaCreacion=DateTime.Now,
                Telefono = usuariosRol.Telefono,
            };
            _repositorio.Usuarios.Agregar(klk);
            _repositorio.GuardarCambios();

            return RedirectToAction("Index", "Home");
        }


    }
}
