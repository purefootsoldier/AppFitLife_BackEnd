using AppFitLife.Application.Interfaces;
using AppFitLife.Domain.Interfaces.Repositories;
using AppFitLife.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppFitLife.Application.Services
{
    public class AuthService : IAuthService<User, Guid>
    {
        private readonly IUserRepository<User, Guid> _repository;

        public AuthService(IUserRepository<User, Guid> repository)
        {
            _repository = repository;
        }

        public void Delete(Guid EntityId)
        {
            _repository.Delete(EntityId);
            _repository.SaveChanges();
        }

        public List<User> GetAll()
        {
            return _repository.GetAll();
        }

        public User GetById(Guid entityID)
        {
            return _repository.GetById(entityID);
        }

        public async Task<User?> Login(string email, byte[] password)
        {
            return await _repository.Login(email, password);
        }

        public async Task Register(User entity)
        {
            await _repository.Register(entity);
            _repository.SaveChanges();
        }

        public void Update(User entity)
        {
            if (entity == null)
            {
                throw new ArgumentNullException(nameof(entity), " el usuario es requerido para ser actualizado");
            }
            _repository.Update(entity);
            _repository.SaveChanges();
        }
    }
}
