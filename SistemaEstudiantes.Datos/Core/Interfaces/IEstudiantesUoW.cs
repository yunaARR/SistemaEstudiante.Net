using SistemaEstudiantes.Datos.Models;
using SistemaEstudiantes.Datos.ViewModels;
using SistemaEstudiantes.Net.Data;

namespace SistemaEstudiantes.Datos.Core.Interfaces
{
    public interface IEstudiantesUoW : IUnitOfWork<EstudiantesDbContext>
    {
        IRepositorio<Asistencias> Asistencia { get; }
        IRepositorio<Calificaciones> Calificaciones { get; }
        IRepositorio<Cursos> Cursos { get; }
       
        IRepositorio<Estudiantes> Estudiantes { get; }
        IRepositorio<Inscripciones> Inscripciones { get; }
        IRepositorio<Materias> Materias { get; }
        IRepositorio<Profesores> Profesores { get; }
        IRepositorio<Representantes> Representante { get; }
        IRepositorio<Usuarios> Usuarios { get; }
        IRepositorio<Sliders> Sliderss { get; }


    }
}
