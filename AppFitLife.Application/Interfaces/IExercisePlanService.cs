using AppFitLife.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppFitLife.Application.Interfaces
{
    public interface IExercisePlanService<TEntity, TEntityID> 
        : IAdd<TEntity>, IGet<TEntity, TEntityID>
    {
    }
}
