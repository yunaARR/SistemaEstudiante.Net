using Microsoft.AspNetCore.Mvc;
using SistemaEstudiantes.Datos.Core.Interfaces;
using SistemaEstudiantes.Datos.Core.Repositorios;
using SistemaEstudiantes.Datos.DTOS;
using SistemaEstudiantes.Datos.Models;

namespace SistemaEstudiantes.Net.Project.Admins.Controllers
{
    public class MateriasController : Controller
    {
        private readonly IEstudiantesUoW _repositorio;
        public MateriasController(IEstudiantesUoW repositorio)
        {
            _repositorio = repositorio;

        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(MateriasDTOS model)
        {
            
            var Materias = new Materias
            {
               
                Nombre = model.Nombre,
               
                Descripcion = model.Descripcion,
               
                Estado = model.Estado
            };


            _repositorio.Materias.Agregar(Materias);
            _repositorio.GuardarCambios();

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var profesores = _repositorio.Materias.Buscar(t => t.IdMateria == id).FirstOrDefault();

            if (profesores == null)
                return NotFound();

            return View(profesores);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Materias model)
        {
            if (!ModelState.IsValid)
                return View(model);

            _repositorio.Materias.Actualizar(model);
            _repositorio.GuardarCambios();

            return RedirectToAction(nameof(Index));
        }
        [HttpDelete]
        public IActionResult Delete(int id)
        {
            var materiass = _repositorio.Materias.Buscar(e => e.IdMateria == id).FirstOrDefault();

            if (materiass == null)
            {
                return Json(new { success = false, message = "Error removiendo Estudiante" });
            }


            _repositorio.Materias.Eliminar(materiass);
            _repositorio.GuardarCambios();

            return Json(new { success = true, message = "profesores removido correctamente" });
        }

        #region Llamada ala API
        [HttpGet]
        public IActionResult GetAll()
        {
            var resultado = _repositorio.Materias.BuscarTodo();

            return Json(new { data = resultado });
        }
        #endregion

    }
}
