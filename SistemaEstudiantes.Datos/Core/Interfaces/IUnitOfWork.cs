using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaEstudiantes.Datos.Core.Interfaces
{
    public interface IUnitOfWork<TContext> : IDisposable where TContext : DbContext
    {
        void GuardarCambios();
        Task GuardarCambiosAsync();
        Task BeginAsync();
        Task CommitAsync();
        Task RollbackAsync();
    }
}
