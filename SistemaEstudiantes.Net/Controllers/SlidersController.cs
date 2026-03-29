using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaEstudiantes.Datos.Core.Interfaces;
using SistemaEstudiantes.Datos.DTOS;
using SistemaEstudiantes.Datos.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SistemaEstudiantes.Net.Project.Admins.Controllers
{
    public class SlidersController : Controller
    {
        private readonly IEstudiantesUoW _repositorio;
        private readonly IWebHostEnvironment _HostingEnvironment;
        public SlidersController(IEstudiantesUoW repositorio, IWebHostEnvironment hostEnvironment)
        {

            _repositorio = repositorio;
            _HostingEnvironment = hostEnvironment;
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
        [ValidateAntiForgeryToken]
        public IActionResult Create(SlidersDTOS model)
        {
            var archivos = HttpContext.Request.Form.Files;
            string rutaPrincipal = _HostingEnvironment.WebRootPath;

            var sliders = new Sliders
            {

                Nombre = model.Nombre,
                Estado = model.Estado,
                UrlImagen = model.UrlImagen,
            };


            if (archivos.Count > 0)
            {
                var subidas = Path.Combine(rutaPrincipal, "imagenes", "sliders");

                if (!Directory.Exists(subidas))
                    Directory.CreateDirectory(subidas);

                var nombreArchivo = Path.GetFileName(archivos[0].FileName);
                var rutaCompleta = Path.Combine(subidas, nombreArchivo);

                using (var fileStreams = new FileStream(rutaCompleta, FileMode.Create))
                {
                    archivos[0].CopyTo(fileStreams);
                }

                sliders.UrlImagen = $"/imagenes/sliders/{nombreArchivo}";
            }

            _repositorio.Sliderss.Agregar(sliders);
            _repositorio.GuardarCambios();

            return RedirectToAction(nameof(Index));
        }



        [HttpGet]
        public IActionResult Edit(int id)
        {
            var sliders = _repositorio.Sliderss.Buscar(t => t.Id == id).FirstOrDefault();

            if (sliders == null)
                return NotFound();

            return View(sliders);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Sliders model)
        {
            try
            {
                if (!ModelState.IsValid)
                    return View(model);

                _repositorio.Sliderss.Actualizar(model);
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
            var sliders = _repositorio.Sliderss.Buscar(e => e.Id == id).FirstOrDefault();

            if (sliders == null)
            {
                return Json(new { success = false, message = "Error removiendo slider" });
            }

            string wwwRootPath = _HostingEnvironment.WebRootPath;

            if (!string.IsNullOrEmpty(sliders.UrlImagen))
            {
                var rutaImagen = Path.Combine(wwwRootPath, sliders.UrlImagen.TrimStart('\\'));

                if (System.IO.File.Exists(rutaImagen))
                {
                    System.IO.File.Delete(rutaImagen);
                }
            }

            _repositorio.Sliderss.Eliminar(sliders);
            _repositorio.GuardarCambios();

            return Json(new { success = true, message = "Estudiante removido slider" });
        }


        #region Llamada ala API
        [HttpGet]
        public IActionResult GetAll()
        {
            var resultado = _repositorio.Sliderss.BuscarTodo();

            return Json(new { data = resultado });

        }
        #endregion

    }
}
