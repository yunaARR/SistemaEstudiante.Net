using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SistemaEstudiantes.Datos.Core.Interfaces;
using SistemaEstudiantes.Datos.DTOS;
using SistemaEstudiantes.Datos.Models;

namespace SistemaEstudiantes.Net.Project.Admins.Controllers
{
    public class ProfesoresController : Controller
    {

        private readonly IEstudiantesUoW _repositorio;

        public ProfesoresController(IEstudiantesUoW repositorio)
        {
            _repositorio = repositorio;
           
        }
        // GET: ProfesoresController
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(ProfesoresDTOS model)
        {

            

            var profesores = new Profesores
            {
                Apellido = model.Apellido,
                Nombre = model.Nombre,
                Especialidad = model.Especialidad,
                Direccion = model.Direccion,
                Telefono = model.Telefono,
                correo = model.correo,
                FechaContratacion = DateTime.Now,
                Estado = model.Estado
            };


            _repositorio.Profesores.Agregar(profesores);
            _repositorio.GuardarCambios();

            return RedirectToAction(nameof(Index));
        }


        [HttpGet]
        public IActionResult Edit(int id)
        {
            var profesores = _repositorio.Profesores.Buscar(t => t.IdProfesor == id).FirstOrDefault();

            if (profesores == null)
                return NotFound();

            return View(profesores);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Profesores model)
        {
            if (!ModelState.IsValid)
                return View(model);

            _repositorio.Profesores.Actualizar(model);
            _repositorio.GuardarCambios();

            return RedirectToAction(nameof(Index));
        }

        // POST: ProfesoresController/Delete/5

        [HttpDelete]
        public IActionResult Delete(int id)
        {
            var profesores = _repositorio.Profesores.Buscar(e => e.IdProfesor    == id).FirstOrDefault();

            if (profesores == null)
            {
                return Json(new { success = false, message = "Error removiendo Estudiante" });
            }


            _repositorio.Profesores.Eliminar(profesores);
            _repositorio.GuardarCambios();

            return Json(new { success = true, message = "profesores removido correctamente" });
        }


        #region Llamada ala API
        [HttpGet]
        public IActionResult GetAll()
        {
            var resultado = _repositorio.Profesores.BuscarTodo();

            return Json(new { data = resultado });
        }
        #endregion
    }
}
