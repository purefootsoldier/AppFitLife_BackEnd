using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppFitLife.Domain.Interfaces.Repositories
{
    public interface IUserRepository<TEntity, TEntityID> :
        IUpdate<TEntity>,
        IDelete<TEntityID>,
        IGet<TEntity, TEntityID>,
        ITransaction
    {
        Task Register(TEntity entity);
        Task<TEntity?> Login(string email, byte[] password);
    }
}
