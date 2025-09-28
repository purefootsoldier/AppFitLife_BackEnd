using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppFitLife.Domain.Interfaces.Repositories
{
    public interface IExercisePlanRepository<TEntity, TEntityID> 
        : 
        ICreate<TEntity>, 
        ITransaction
    {
    }
}
