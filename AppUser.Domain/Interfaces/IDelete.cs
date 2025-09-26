using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppFitLife.Domain.Interfaces
{
    public interface IDelete<TEntityID>
    {
        void Delete(TEntityID EntityId);
    }
}
