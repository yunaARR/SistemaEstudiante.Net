using SistemaEstudiantes.Datos.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace SistemaEstudiantes.Datos.Core.Interfaces
{
    public interface IRepositorio<T> where T : class
    {
        IEnumerable<T> Buscar(Expression<Func<T, bool>> predicate);
        T BuscarPorId(int Id);
        IEnumerable<T> BuscarTodo();
        IQueryable<T> Consultar();
        IQueryable<T> Consultar(Expression<Func<T, bool>> predicate);
        void Agregar(T entity);
        void AgregarColeccion(IEnumerable<T> entidad);
        void Eliminar(T entity);
        void EliminarColeccion(IEnumerable<T> entidades);
        void Actualizar(T entidad);

        #region Metodos Asincrono
        Task AgregarAsincrono(T entidad);
        Task ActualizarAsincrono(T entidad);
        Task<bool> ExisteAsincrono(Expression<Func<T, bool>> accion);
        Task<T?> BuscarUnicoAsincrono(Expression<Func<T, bool>> accion);
        Task<IQueryable<T>> BuscarAsincrono(Expression<Func<T, bool>> accion);


        Task<IReadOnlyList<T>> BuscarTodoAsincrono();
        Task<int> ContarAsincrono();
        Task<int> ContarAsincrono(Expression<Func<T, bool>> predicate);
        Task<int> ContarAsincrono(IQueryable<T> query);
       

        #endregion

    }
}
