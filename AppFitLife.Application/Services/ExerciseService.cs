using AppFitLife.Application.Interfaces;
using AppFitLife.Domain;
using AppFitLife.Domain.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppFitLife.Application.Services
{
    public class ExerciseService : IBaseService<Exercise, Guid>
    {
        private readonly IBaseRepository<Exercise, Guid> _repository;

        public ExerciseService(IBaseRepository<Exercise, Guid> repository)
        {
            _repository = repository;
        }

        public Exercise Create(Exercise entity)
        {
            if (entity == null)
            {
                throw new ArgumentNullException(nameof(entity), " el ejercicio es requerido");
            }

            var resultExercise = _repository.Create(entity);
            return resultExercise;
        }

        public void Delete(Guid EntityId)
        {
            _repository.Delete(EntityId);
        }

        public void Update(Exercise entity)
        {
            if (entity == null)
            {
                throw new ArgumentNullException(nameof(entity), " el ejercicio es requerido para ser actualizado");
            }
            _repository.Update(entity);
            _repository.SaveChanges();
        }

        public List<Exercise> GetAll()
        {
            return _repository.GetAll();
        }

        public List<Exercise> GetAllById(Guid id)
        {
            return _repository.GetAllById(id);
        }

        public Exercise GetById(Guid entityID)
        {
            return _repository.GetById(entityID);
        }
    }
}
