using AppFitLife.Domain;
using AppFitLife.Domain.Interfaces.Repositories;
using AppFitLife.Infrastructure.Data.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace AppFitLife.Infrastructure.Data.Repositories
{
    public class ExercisePlanRepository : IBaseRepository<ExercisePlan, Guid>
    {
        private dbContext db;
        public ExercisePlanRepository(dbContext _db)
        {
            db = _db;
        }

        public ExercisePlan Create(ExercisePlan entity)
        {
            entity.Id = Guid.NewGuid();
            db.ExercisePlans.Add(entity);
            return entity;
        }

        public void Delete(Guid EntityId)
        {
            var selectedPlan = db.ExercisePlans.Where(e => e.Id == EntityId).FirstOrDefault();
            if (selectedPlan != null)
            {
                db.ExercisePlans.Remove(selectedPlan);
                db.Exercises.RemoveRange(db.Exercises.Where(e => e.ExercisePlanId == EntityId));
            }
            else
            {
                throw new KeyNotFoundException("Exercise plan not found");
            }
        }

        public void Update(ExercisePlan entity)
        {
            var selectedPlan = db.ExercisePlans.Where(e => e.Id == entity.Id).FirstOrDefault();
            if (selectedPlan != null)
            {
                selectedPlan.Name = entity.Name;
                selectedPlan.Description = entity.Description;
                selectedPlan.UpdatedAt = DateTime.UtcNow;

                db.Entry(selectedPlan).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
            }
            else
            {
                throw new KeyNotFoundException("plan de ejercicios no encontrado");
            }
        }

        public List<ExercisePlan> GetAll()
        {
            return db.ExercisePlans.ToList();
        }

        public ExercisePlan GetById(Guid entityID)
        {
            try {                 
                var plan = db.ExercisePlans.Where(e => e.Id == entityID).FirstOrDefault();
                if (plan == null)
                {
                    throw new KeyNotFoundException("plan de ejercicios no encontrado");
                }
                return plan;
            }
            catch (Exception ex)
            {
                throw new HttpRequestException("Error retrieving exercise plan", ex);
            }
        }

        public void SaveChanges()
        {
            db.SaveChanges();
        }

        public List<ExercisePlan> GetAllById(Guid id)
        {
            return db.ExercisePlans
                .Where(e => e.UserId == id)
                .Include(e => e.Exercises)
                .ToList();
        }
    }
}
