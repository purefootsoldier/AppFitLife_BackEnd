using AppFitLife.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppFitLife.Application.Interfaces
{
   public interface IBaseService<TEntity, TEntityID> 
        : 
        ICreate<TEntity>,
        IUpdate<TEntity>,
        IDelete<TEntityID>,
        IGet<TEntity,TEntityID>,
        IGetAllById<TEntity, TEntityID>
    {
    }
}
