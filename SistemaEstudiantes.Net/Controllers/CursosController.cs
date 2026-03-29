using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SistemaEstudiantes.Datos.Core.Interfaces;
using SistemaEstudiantes.Datos.DTOS;
using SistemaEstudiantes.Datos.Models;
using SistemaEstudiantes.Datos.ViewModels;

namespace SistemaEstudiantes.Net.Project.Admins.Controllers
{
    public class CursosController : Controller
    {
        private readonly IEstudiantesUoW _repositorio;


        public CursosController(IEstudiantesUoW repositorio)
        {
            _repositorio = repositorio;

        }


        public IActionResult Index()
        {
            return View();
        }
        


        [HttpGet]
        public IActionResult Create()
        {
            CursosVM cursos = new CursosVM();
            cursos.Listadeprofesores = _repositorio.Profesores.BuscarTodo().Select(s => new SelectListItem()
            {
                Text = s.Nombre,
                Value = s.IdProfesor.ToString()
            });
            return View(cursos);
        }

        [HttpPost]
        public IActionResult Create(CursosVM model)
        {

            var cursos = new Cursos
            {
                NombreGrado = model.Cursos.NombreGrado,
                Nivel = model.Cursos.Nivel,
              

                IdProfesorGuia = model.Cursos.IdProfesorGuia,

            };


            _repositorio.Cursos.Agregar(cursos);
            _repositorio.GuardarCambios();

            return RedirectToAction(nameof(Index));
        }
        ////Asistencias
        //[HttpGet]
        //public IActionResult Asistencias(int id)
        //{
        //  var inscripcion = _repositorio.Inscripciones.BuscarPorId(id);


        //    InscripcionesVM klk = new InscripcionesVM();
          
        //    {
        //        klk.Inscripciones = inscripcion,
        //       klk.ListaDeEstudiantes= _repositorio.Estudiantes
        //    .BuscarTodo()
        //    .Select(s => new SelectListItem
        //    {
        //        Text = s.Nombre,
        //        Value = s.Id.ToString()
        //    });

        //    }

        //    return View(klk);
        //}
         
        //[HttpPost]
        //public IActionResult Asistencias() 
        //{

        //    return View();
        //}

        [HttpGet]
       
      public IActionResult Edit(int id)
        {
            CursosVM modelo = new CursosVM();
            modelo.Cursos = _repositorio.Cursos.BuscarPorId(id);
            modelo.Listadeprofesores = _repositorio.Profesores.BuscarTodo().Select(s => new SelectListItem()
            {
                Text = s.Nombre,
                Value = s.IdProfesor.ToString()
            });
           

            return View(modelo);
        }
        [HttpPost]
        public IActionResult Edit(CursosVM cursos)
        {

            try
            {
                if (!ModelState.IsValid)
                    return View(cursos.Cursos);

                _repositorio.Cursos.Actualizar(cursos.Cursos);
                _repositorio.GuardarCambios();
            }
            catch (Exception ex)
            {
                var p = ex.Message;
                throw;
            }


            return RedirectToAction(nameof(Index));
        }

        
        [HttpDelete]
        public IActionResult Delete(int id)
        {
            var cursos = _repositorio.Cursos.Buscar(e => e.IdGrado == id).FirstOrDefault();

            if (cursos == null)
            {
                return Json(new { success = false, message = "Error removiendo Estudiante" });
            }


            _repositorio.Cursos.Eliminar(cursos);
            _repositorio.GuardarCambios();

            return Json(new { success = true, message = "Estudiante removido correctamente" });
        }


       


        #region Llamada ala API
        [HttpGet]
        public IActionResult GetAll()
        {
            var resultado = _repositorio.Cursos.BuscarTodo();

            return Json(new { data = resultado });
        }
        #endregion
    }
}
