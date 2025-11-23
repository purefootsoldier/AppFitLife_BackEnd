using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AppFitLife.Domain;
using AppFitLife.Domain.Interfaces.Repositories;
using AppFitLife.Infrastructure.Data.Contexts;
using AppFitLife.Infrastructure.Data.Utils;
using System.Text;

namespace AppFitLife.Infrastructure.Data.Repositories
{
    public class UserRepository : IUserRepository<User, Guid>
    {
        private readonly dbContext db;
        private const string Secret = "YourSecretKey"; // Use a secure key in production

        public UserRepository(dbContext context)
        {
            db = context;
        }

        public void Delete(Guid entityId)
        {
            var entity = db.Users.FirstOrDefault(u => u.Id == entityId);
            if (entity != null)
            {
                db.Users.Remove(entity);
            }
            else
            {
                throw new KeyNotFoundException("User not found");
            }
        }

        public void Update(User entity)
        {
            var user = db.Users.FirstOrDefault(u => u.Id == entity.Id);
            if (user != null)
            {
                user.FirstName = entity.FirstName;
                user.LastName = entity.LastName;
                user.Username = entity.Username;
                user.Email = entity.Email;
                user.Password = entity.Password;
                user.Weight = entity.Weight;
                user.Height = entity.Height;
                user.Age = entity.Age;
                user.UpdatedAt = DateTime.UtcNow;
                db.Entry(user).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
            }
            else
            {
                throw new KeyNotFoundException("User not found");
            }
        }

        public List<User> GetAll()
        {
            return db.Users.ToList();
        }

        public User GetById(Guid entityID)
        {
            var entity = db.Users.FirstOrDefault(u => u.Id == entityID);
            if (entity == null)
                throw new KeyNotFoundException("User not found");
            return entity;
        }

        public void SaveChanges()
        {
            db.SaveChanges();
        }

        public async Task Register(User entity)
        {
            entity.Id = Guid.NewGuid();
            entity.Password = CryptoUtil.EncryptPassword(Encoding.UTF8.GetString(entity.Password), Secret);
            db.Users.Add(entity);
            await db.SaveChangesAsync();
        }

        public async Task<User?> Login(string email, byte[] password)
        {
            var user = db.Users.FirstOrDefault(u => u.Email == email);
            if (user != null && CryptoUtil.VerifyPassword(Encoding.UTF8.GetString(password), user.Password, Secret))
            {
                return await Task.FromResult(user);
            }
            return null;
        }
    }
}