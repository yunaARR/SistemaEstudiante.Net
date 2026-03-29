using Microsoft.EntityFrameworkCore;
using SistemaEstudiantes.Datos.Core.Interfaces;
using SistemaEstudiantes.Datos.Models;
using SistemaEstudiantes.Net.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace SistemaEstudiantes.Datos.Core.Repositorios
{


    public class Repositorio<T> : IRepositorio<T> where T : class
    {
        protected readonly EstudiantesDbContext _context;
        protected readonly DbContext Context;
        internal DbSet<T> dbSet;
        public Repositorio(EstudiantesDbContext context)
        {
            _context = context;
        }


        public void Add(T entidad)
        {
            dbSet.Add(entidad);

        }

        public void Agregar(T entidad)
        {
            _context.Set<T>().Add(entidad);
            
        }

        public void AgregarColeccion(IEnumerable<T> entidad)
        {
            _context.Set<T>().AddRange(entidad);
        }

        public void Eliminar(T entidad)
        {
            var entry = _context.Entry(entidad);
            if (entry.State == EntityState.Detached)
            {
                _context.Set<T>().Attach(entidad);
            }
            _context.Set<T>().Remove(entidad);
        }

        public void EliminarColeccion(IEnumerable<T> entidades)
        {
            if (entidades == null || !entidades.Any())
                return;

            var entidadesList = entidades.ToList();
            foreach (var entidad in entidadesList)
            {
                var entry = _context.Entry(entidad);
                if (entry.State == EntityState.Detached)
                {
                    _context.Set<T>().Attach(entidad);
                }
            }
            _context.Set<T>().RemoveRange(entidadesList);
        }

        public IEnumerable<T> Buscar()
        {
            return _context.Set<T>().AsEnumerable();
        }

        public IEnumerable<T> Buscar(Expression<Func<T, bool>> accion)
        {
            return _context.Set<T>().Where(accion).AsEnumerable();
        }

        public T BuscarPorId(int Id)
        {
            return _context.Set<T>().Find(Id)!;
        }

        public IEnumerable<T> BuscarTodo()
        {
            return _context.Set<T>().AsEnumerable();
        }

        public IQueryable<T> Consultar()
        {
            return _context.Set<T>().AsQueryable<T>();
        }

        public IQueryable<T> Consultar(Expression<Func<T, bool>> accion)
        {
            return _context.Set<T>().Where(accion).AsQueryable();
        }

        public void Actualizar(T entidad)
        {
            _context.Set<T>().Update(entidad);
        }

        #region Metodos Asincronos
        public async Task AgregarAsincrono(T entidad)
        {
            await _context.Set<T>().AddAsync(entidad);
        }

        public Task ActualizarAsincrono(T entidad)
        {
            _context.Set<T>().Update(entidad);
            return Task.CompletedTask;
        }

        public Task<IQueryable<T>> BuscarAsincrono(Expression<Func<T, bool>> accion)
        {
            return Task.FromResult(_context.Set<T>().Where(accion));
        }

        public Task<T?> BuscarUnicoAsincrono(Expression<Func<T, bool>> accion)
        {
            return _context.Set<T>().Where(accion).FirstOrDefaultAsync();
        }

        public async Task<bool> ExisteAsincrono(Expression<Func<T, bool>> accion)
        {
            return await _context.Set<T>().AnyAsync(accion);
        }

        public async Task<IReadOnlyList<T>> BuscarTodoAsincrono()
        {
            return await _context.Set<T>().ToListAsync();
        }

        public async Task<T> BuscarPorIdAsincrono(int id)
        {
            return (await _context.Set<T>().FindAsync(id))!;
        }

        public async Task<int> ContarAsincrono()
        {
            return await _context.Set<T>().CountAsync();
        }

        public async Task<int> ContarAsincrono(Expression<Func<T, bool>> predicate)
        {
            return await _context.Set<T>().Where(predicate).CountAsync();
        }

        public async Task<int> ContarAsincrono(IQueryable<T> query)
        {
            return await query.CountAsync();
        }



        #endregion

    }

}
