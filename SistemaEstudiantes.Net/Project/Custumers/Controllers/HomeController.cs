using Microsoft.AspNetCore.Mvc;
using SistemaEstudiantes.Datos.Core.Interfaces;
using SistemaEstudiantes.Datos.Models;
using SistemaEstudiantes.Datos.ViewModels;
using SistemaEstudiantes.Net.Data;
using System.Diagnostics;

namespace SistemaEstudiantes.Net.Project.Custumers.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly EstudiantesDbContext _context;
        private readonly IEstudiantesUoW _repositorio;

        public HomeController(ILogger<HomeController> logger, IEstudiantesUoW repositorio, EstudiantesDbContext estudiantes)
        {
            _context = estudiantes;
            _logger = logger;
            _repositorio = repositorio;
        }

        public IActionResult Index()
        {
            var hola= _context.estudiantes.ToList();

           //var Dashboard = Every
            return View(hola);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
