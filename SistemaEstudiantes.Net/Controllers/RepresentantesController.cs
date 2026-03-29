using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SistemaEstudiantes.Datos.Core.Interfaces;
using SistemaEstudiantes.Datos.Models;
using SistemaEstudiantes.Datos.ViewModels;

namespace SistemaEstudiantes.Net.Project.Admins.Controllers
{
    public class RepresentantesController : Controller
    {
        private readonly IEstudiantesUoW _repositorio;

      public RepresentantesController(IEstudiantesUoW repositorio)
        {
            _repositorio = repositorio;
        }
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Detalles(int id)
        {
          
         var resultado = _repositorio.Representante.Consultar(t => t.IdRepresentantes == id).FirstOrDefault();

            if (resultado == null)
                return NotFound();
            return View(resultado);

        }
        [HttpGet]
        public IActionResult Create()
        {
            RepresentantesVM R = new RepresentantesVM();
            R.ListaDeRepresentantes = _repositorio.Estudiantes.BuscarTodo().Select(s => new SelectListItem()
            {
                Text = s.Nombre,
                Value = s.Id.ToString()
            });
            return View(R);
        }


        [HttpPost]
        public IActionResult Create(RepresentantesVM model)
        {


            Representantes representantes = new Representantes
            {
                Nombre = model.Representante.Nombre,
                Apellido = model.Representante.Apellido,
                Cedula = model.Representante.Cedula,
                Telefono = model.Representante.Telefono,
                Email = model.Representante.Email,
                Direccion = model.Representante.Direccion,
                RelacionConEstudiante = model.Representante.RelacionConEstudiante,
                Estado = model.Representante.Estado,
                FechaIngresoSistema = DateTime.Now,
                IdEstudiante = model.Representante.IdEstudiante
            };
            _repositorio.Representante.Agregar(representantes);
            _repositorio.GuardarCambios();


            return RedirectToAction(nameof(Index));   
        }
        [HttpDelete]
        public IActionResult Delete(int id)
        {
            var representantes = _repositorio.Representante.Buscar(e => e.IdRepresentantes == id).FirstOrDefault();

            if (representantes == null)
            {
                return Json(new { success = false, message = "Error removiendo Estudiante" });
            }


            _repositorio.Representante.Eliminar(representantes);
            _repositorio.GuardarCambios();

            return Json(new { success = true, message = "profesores removido correctamente" });
        }

        #region Llamada ala API
        [HttpGet]
        public IActionResult GetAll()
        {
            try
            {
                var resultado = _repositorio.Representante.Consultar().Include(i=> i.Estudiante).Select(s => new
                {
                    idRepresentante = s.IdRepresentantes,

                    nombre = s.Nombre,

                    apellido = s.Apellido,

                    cedula = s.Cedula,

                    telefono = s.Telefono,

                    email = s.Email,
                    estado = s.Estado,
                    idEstudiante= s.IdEstudiante,

                }).ToList();

                return Json(new { data = resultado });
            }
            catch (Exception ex)
            {
                var p = ex.Message;
                throw;
            }
        }
        #endregion
    }
}
