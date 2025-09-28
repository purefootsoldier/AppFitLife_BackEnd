using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppFitLife.Domain.Interfaces
{
    public interface IGetAllById<TEntity, TEntityID>
    {
        List<TEntity> GetAllById(TEntityID id);
    }
}
