using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SistemaEstudiantes.Datos.Core.Interfaces;
using SistemaEstudiantes.Datos.Models;
using SistemaEstudiantes.Datos.ViewModels;

namespace SistemaEstudiantes.Net.Project.Admins.Controllers
{
    public class InscripcionesController : Controller
    {
        private readonly IEstudiantesUoW _repositorio;


        public InscripcionesController(IEstudiantesUoW repositorio)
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
          
            InscripcionesVM vm = new InscripcionesVM

            {
                Inscripciones = new Inscripciones(),

                ListaDeEstudiantes = _repositorio.Estudiantes.BuscarTodo()
                    .Select(e => new SelectListItem
                    {
                        Text = e.Nombre,
                        Value = e.Id.ToString()
                    }),

                ListaDeCursos = _repositorio.Cursos.BuscarTodo()
                    .Select(c => new SelectListItem
                    {
                        Text = c.NombreGrado,
                        Value = c.IdGrado.ToString()
                    })
                      }
            ;

            return View(vm);
        }

        
        [HttpPost]
        public IActionResult Create(InscripcionesVM model)
        {
           

            var inscripciones = new Inscripciones
            {

                

                IdEstudiantes = model.Inscripciones.IdEstudiantes,
                IdGrado = model.Inscripciones.IdGrado,
                AnoEscolar = model.Inscripciones.AnoEscolar,
                FechaInscripcion = DateTime.Now,
                Estado = model.Inscripciones.Estado
              
            };


            _repositorio.Inscripciones.Agregar(inscripciones);
            _repositorio.GuardarCambios();

            return RedirectToAction(nameof(Index));
        }


        [HttpGet]
        public IActionResult Edit(int id)
        {

            InscripcionesVM modelo = new InscripcionesVM();
            modelo.Inscripciones = _repositorio.Inscripciones.BuscarPorId(id);
            modelo.ListaDeEstudiantes = _repositorio.Estudiantes.BuscarTodo().Select(s => new SelectListItem()
            {
                Text = s.Nombre,
                Value = s.Id.ToString()
            });

            modelo.Inscripciones = _repositorio.Inscripciones.BuscarPorId(id);
            modelo.ListaDeCursos = _repositorio.Cursos.BuscarTodo().Select(s => new SelectListItem()
            {
                Text = s.NombreGrado,
                Value = s.IdGrado.ToString()
            });


            return View(modelo);


        }


        [HttpPost]
        public IActionResult Edit(InscripcionesVM model)
        {


            InscripcionesVM modelo = new InscripcionesVM();
            
            modelo.ListaDeEstudiantes = _repositorio.Estudiantes.BuscarTodo().Select(s => new SelectListItem()
            {
                Text = s.Nombre,
                Value = s.Id.ToString()
            });

           
            modelo.ListaDeCursos = _repositorio.Cursos.BuscarTodo().Select(s => new SelectListItem()
            {
                Text = s.NombreGrado,
                Value = s.IdGrado.ToString()
            });
            _repositorio.Inscripciones.Actualizar(model.Inscripciones);
            _repositorio.GuardarCambios();



            return RedirectToAction(nameof(Index));
        }


        #region Llamada ala API
        [HttpGet]
        public IActionResult GetAll()
        {
            
            try
            {
                var resultado = _repositorio.Inscripciones.Consultar().Include(x => x.estudiantes).Select(s => new
                {
                    IdInscripcion = s.IdInscripcion,
                    estudiante = s.estudiantes.Nombre,
                    IdGrado = s.IdGrado,
                    anoEscolar = s.AnoEscolar,
                    fechaInscripcion = s.FechaInscripcion,
                    estado = s.Estado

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
