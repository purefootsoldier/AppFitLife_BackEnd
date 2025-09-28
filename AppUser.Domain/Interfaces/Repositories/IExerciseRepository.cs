using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppFitLife.Domain.Interfaces.Repositories
{
    public interface IExerciseRepository<TEntity, TEntityID> 
        : ICreate<TEntity>,
        IUpdate<TEntity>,
        IDelete<TEntityID>,
        IGet<TEntity, TEntityID>,
        IGetAllById<TEntity, TEntityID>,
        ITransaction
    {
    }
}
