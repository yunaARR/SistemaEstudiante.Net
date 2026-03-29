using Microsoft.EntityFrameworkCore;
using SistemaEstudiantes.Net.Data;
using SistemaEstudiantes.Datos.Core.Interfaces;
using SistemaEstudiantes.Datos.Core.Repositorios;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Registrar DbContext
builder.Services.AddDbContext<EstudiantesDbContext>(opciones =>
    opciones.UseSqlServer(builder.Configuration.GetConnectionString("ConexionSql")));

// 🔥 Registrar Repositorios
builder.Services.AddScoped(typeof(IRepositorio<>), typeof(Repositorio<>));

// 🔥 Registrar UnitOfWork
builder.Services.AddScoped<IEstudiantesUoW, EstudiantesUoW>();

var app = builder.Build();

// Configure
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
