using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AppFitLife.Domain.Interfaces;
namespace AppFitLife.Application.Interfaces
{
    internal interface IAuthService<TEntity, TEntityID>
        :
        IUpdate<TEntity>,
        IDelete<TEntityID>,
        IGet<TEntity, TEntityID>
    {
        Task Register(TEntity entity);
        Task<TEntity?> Login(string email, byte[] password);
    }
}
