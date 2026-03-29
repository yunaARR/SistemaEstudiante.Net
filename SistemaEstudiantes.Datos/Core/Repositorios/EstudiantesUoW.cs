using SistemaEstudiantes.Datos.Core.Interfaces;
using SistemaEstudiantes.Datos.Models;
using SistemaEstudiantes.Datos.Core.Repositorios;
using SistemaEstudiantes.Net.Data;

namespace SistemaEstudiantes.Datos.Core.Repositorios
{
    public class EstudiantesUoW : IEstudiantesUoW
    {
        private readonly EstudiantesDbContext _context;

        // Repositorios específicos del sistema de estudiantes

        public IRepositorio<Asistencias> Asistencia { get; set; }
        public IRepositorio<Calificaciones> Calificaciones { get; set; }
        public IRepositorio<Cursos> Cursos { get; set; }
        public IRepositorio<Estudiantes> Estudiantes { get; set; }
        public IRepositorio<Inscripciones> Inscripciones { get; set; }
        public IRepositorio<Materias> Materias { get; set; }
        public IRepositorio<Profesores> Profesores { get; set; }
        public IRepositorio<Representantes> Representante { get; set; }
        public IRepositorio<Usuarios> Usuarios { get; set; }

        public IRepositorio<Sliders> Sliderss { get; set; }


        public EstudiantesUoW(EstudiantesDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));

            // Inicializar repositorios reales del sistema
            Estudiantes = new Repositorio<Estudiantes>(context);
            Asistencia = new Repositorio<Asistencias>(context);
            Calificaciones = new Repositorio<Calificaciones>(context);
            Cursos = new Repositorio<Cursos>(context);

            Inscripciones = new Repositorio<Inscripciones>(context);
            Materias = new Repositorio<Materias>(context);
            Profesores = new Repositorio<Profesores>(context);
            Representante = new Repositorio<Representantes>(context);
            Usuarios = new Repositorio<Usuarios>(context);
            Sliderss = new Repositorio<Sliders>(context);
        }

        public void GuardarCambios()
        {
            _context.SaveChanges();
        }

        public async Task GuardarCambiosAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task<bool> CanConnectAsync()
        {
            try
            {
                return await _context.Database.CanConnectAsync();
            }
            catch
            {
                return false;
            }
        }

        public void Dispose()
        {
            _context.Dispose();
        }

        // Método genérico
        public IRepositorio<T> Repositorio<T>() where T : class
        {
            return new Repositorio<T>(_context);
        }

        #region Transacciones
        public async Task BeginAsync()
        {
            await _context.Database.BeginTransactionAsync();
        }

        public async Task CommitAsync()
        {
            await _context.Database.CommitTransactionAsync();
        }

        public async Task RollbackAsync()
        {
            await _context.Database.RollbackTransactionAsync();
        }
        #endregion
    }
}
