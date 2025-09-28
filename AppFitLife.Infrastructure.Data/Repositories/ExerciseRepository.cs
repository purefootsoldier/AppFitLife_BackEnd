using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AppFitLife.Domain;
using AppFitLife.Domain.Interfaces.Repositories;
using AppFitLife.Infrastructure.Data.Contexts;

namespace AppFitLife.Infrastructure.Data.Repositories
{
    public class ExerciseRepository : IBaseRepository<Exercise, Guid>
    {
        private dbContext db;

        public ExerciseRepository(dbContext _db)
        {
            db = _db;
        }

        public Exercise Create(Exercise entity)
        {
            if (entity == null)
            {
                throw new ArgumentNullException(nameof(entity), "Exercise entity is required");
            }
            else if (entity.ExercisePlanId == Guid.Empty)
            {
                throw new ArgumentException("ExercisePlanId is required", nameof(entity.ExercisePlanId));
            }
            try
            {
                entity.Id = Guid.NewGuid();
                db.Exercises.Add(entity);
                db.SaveChanges();
                return entity;
            }
            catch (Exception ex)
            {
                throw new ArgumentException("Error creating exercise", ex);
            }
        }

        public void Delete(Guid EntityId)
        {
            var selectedExercise = db.Exercises.Where(e => e.Id == EntityId).FirstOrDefault();
            if (selectedExercise != null)
            {
                db.Exercises.Remove(selectedExercise);
                db.SaveChanges();
            }
            else
            {
                throw new KeyNotFoundException("Exercise not found");
            }
        }

        public void Update(Exercise entity)
        {
            var selectedExercise = db.Exercises.Where(e => e.Id == entity.Id).FirstOrDefault();
            if (selectedExercise != null)
            {
                selectedExercise.Name = entity.Name;
                selectedExercise.Description = entity.Description;
                selectedExercise.StartTime = entity.StartTime;
                selectedExercise.UpdatedAt = DateTime.UtcNow;

                db.Entry(selectedExercise).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                db.SaveChanges();
            }
            else
            {
                throw new KeyNotFoundException("Ejercicio no encontrado");
            }
        }

        public List<Exercise> GetAll()
        {
           return db.Exercises.ToList();
        }

        public List<Exercise> GetAllById(Guid id)
        {
            try {                 
                var exercises = db.Exercises.Where(e => e.ExercisePlanId == id).ToList();
                if (exercises == null || exercises.Count == 0)
                {
                    throw new KeyNotFoundException("No se encontraron ejercicios para el plan dado");
                }
                exercises = exercises.OrderBy(e => e.StartTime).ToList();
                return exercises;
            }
            catch (Exception ex)
            {
                throw new HttpRequestException("Error al buscar los ejercicios", ex);
            }
        }

        public Exercise GetById(Guid entityID)
        {
            try {                 
                var exercise = db.Exercises.Where(e => e.Id == entityID).FirstOrDefault();
                if (exercise == null)
                {
                    throw new KeyNotFoundException("Ejercicio no encontrado");
                }
                return exercise;
            }
            catch (Exception ex)
            {
                throw new HttpRequestException("Error al buscar el ejercicio", ex);
            }
        }

        public void SaveChanges()
        {
            db.SaveChanges();
        }
    }
}
