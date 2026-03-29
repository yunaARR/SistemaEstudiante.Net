using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SistemaEstudiantes.Datos.Core.Interfaces;
using SistemaEstudiantes.Datos.Models;

namespace SistemaEstudiantes.Net.Project.Admins.Controllers
{
    public class AsistenciasController : Controller
    {
        private readonly IEstudiantesUoW _repositorio;


        public AsistenciasController(IEstudiantesUoW repositorio)
        {
            _repositorio = repositorio;
          
        }

        public ActionResult Index()
        {
            return View();
        }
       

        [HttpPost]
     
        public ActionResult Excuse(int id, string comentario)
        {

            var asistencias = _repositorio.Asistencia.Buscar(t => t.IdAsistencia == id).FirstOrDefault();

            if (asistencias == null)
            {
                return Json(new { success = false, message = "Error al mandar comentario" });
            } 
            asistencias.Justificacion =  comentario  ;


            _repositorio.Asistencia.Actualizar(asistencias);
            _repositorio.GuardarCambios();

            return Json(new { success = true, message = "Comentario mandado correctamente" });
        }

        [HttpGet]

        public ActionResult Present(int id) 
        {

            return View();
        }
        
    }
}
