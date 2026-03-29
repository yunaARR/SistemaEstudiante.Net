using Microsoft.EntityFrameworkCore;
using SistemaEstudiantes.Datos.Models;


namespace SistemaEstudiantes.Net.Data
{
    public class EstudiantesDbContext : DbContext
    {
        public EstudiantesDbContext(DbContextOptions<EstudiantesDbContext> options) : base(options)
        {

        }
        public DbSet<Estudiantes> estudiantes { get; set; }

        public DbSet<Asistencias> asistencias { get; set; }

        public DbSet<Calificaciones> calificaciones { get; set; }

        public DbSet<Cursos> cursos { get; set; }

        public DbSet<Inscripciones> inscripciones { get; set; }

        public DbSet<Materias> materias { get; set; }

        public DbSet<Profesores> profesores { get; set; }

        public DbSet<Representantes> representantes { get; set; }

        public DbSet<Usuarios> usuarios{ get; set; }

        public DbSet<Sliders> sliders { get; set; }

        protected override void OnModelCreating (ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Inscripciones>().HasOne(c=> c.estudiantes).WithMany(i => i.Inscripciones);
            modelBuilder.Entity<Representantes>()
                        .HasOne(r => r.Estudiante)
                        .WithMany(e => e.representantes)
                        .HasForeignKey(r => r.IdEstudiante);

            base.OnModelCreating(modelBuilder);
        }

    }
}
