using Microsoft.AspNetCore.Mvc;
using SistemaEstudiantes.Datos.Core.Interfaces;
using SistemaEstudiantes.Datos.DTOS;
using SistemaEstudiantes.Datos.Models;
using SistemaEstudiantes.Datos.ViewModels;

namespace SistemaEstudiantes.Net.Project.Admins.Controllers
{
    public class EstudiantesController : Controller
    {
        private readonly IEstudiantesUoW _repositorio;
        private readonly IWebHostEnvironment _HostingEnvironment;

        public EstudiantesController(IEstudiantesUoW repositorio, IWebHostEnvironment HostingEnvironment)
        {
            _repositorio = repositorio;
            _HostingEnvironment = HostingEnvironment;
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
        public IActionResult Create(EstudiantesDTOS model)
        {
            var archivos = HttpContext.Request.Form.Files;
            string rutaPrincipal = _HostingEnvironment.WebRootPath;

            var estudiante = new Estudiantes
            {
                Apellido = model.Apellido,
                Cedula = model.Cedula,
                CorreoTutor = model.CorreoTutor,
                Direccion = model.Direccion,
                Nombre = model.Nombre,
                Email = model.Email,
                FechaNacimiento = model.FechaNacimiento,
                Genero = model.Genero,
                Telefono = model.Telefono,
                NombreTutor = model.NombreTutor,
                FechaIngreso = DateTime.Now,
                Estado = model.Estado
            };

            
            if (archivos.Count > 0)
            {
                var subidas = Path.Combine(rutaPrincipal, "imagenes", "Estudiantes");

                if (!Directory.Exists(subidas))
                    Directory.CreateDirectory(subidas);

                var nombreArchivo = Path.GetFileName(archivos[0].FileName);
                var rutaCompleta = Path.Combine(subidas, nombreArchivo);

                using (var fileStreams = new FileStream(rutaCompleta, FileMode.Create))
                {
                    archivos[0].CopyTo(fileStreams);
                }

                estudiante.UrlImagen = $"/imagenes/Estudiantes/{nombreArchivo}";
            }

            _repositorio.Estudiantes.Agregar(estudiante);
            _repositorio.GuardarCambios();

            return RedirectToAction(nameof(Index));
        }

       
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var estudiante = _repositorio.Estudiantes.Buscar(t=>t.Id==id).FirstOrDefault();

            if (estudiante == null)
                return NotFound();

            return View(estudiante);
        }

       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Estudiantes model)
        {
            try
            {
                if (!ModelState.IsValid)
                    return View(model);

                _repositorio.Estudiantes.Actualizar(model);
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
            var estudiante = _repositorio.Estudiantes.Buscar(e => e.Id == id).FirstOrDefault();

            if (estudiante == null)
            {
                return Json(new { success = false, message = "Error removiendo Estudiante" });
            }

            string wwwRootPath = _HostingEnvironment.WebRootPath;

            if (!string.IsNullOrEmpty(estudiante.UrlImagen))
            {
                var rutaImagen = Path.Combine(wwwRootPath, estudiante.UrlImagen.TrimStart('\\'));

                if (System.IO.File.Exists(rutaImagen))
                {
                    System.IO.File.Delete(rutaImagen);
                }
            }

            _repositorio.Estudiantes.Eliminar(estudiante);
            _repositorio.GuardarCambios();

            return Json(new { success = true, message = "Estudiante removido correctamente" });
        }

        #region Llamada ala API
        [HttpGet]
        public IActionResult GetAll()
        {
            var resultado = _repositorio.Estudiantes.BuscarTodo();

            return Json(new { data = resultado });
        }
        #endregion
    }
}
