using AppFitLife.Domain;
using AppFitLife.Domain.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppFitLife.Application.Interfaces.Services
{
    public class ExerciseService : IBaseService<Exercise, int>
    {
        private readonly IBaseRepository<Exercise, int> _repository;
        public ExerciseService(IBaseRepository<Exercise, int> repository)
        {
            _repository = repository;
        }
        public Exercise Add(Exercise entity)
        {
            if (entity == null)
            {
                throw new ArgumentNullException(nameof(entity), " el ejercicio es requerido");
            }

            var resultExercise = _repository.Add(entity);
            _repository.SaveChanges();
            return resultExercise;
        }

        public void Delete(int EntityId)
        {
            _repository.Delete(EntityId);
            _repository.SaveChanges();
        }

        public void Edit(Exercise entity)
        {
            if (entity == null)
            {
                throw new ArgumentNullException(nameof(entity), " el ejercicio es requerido para ser editado");
            }
            _repository.Edit(entity);
            _repository.SaveChanges();
        }

        public List<Exercise> GetAll()
        {
            return _repository.GetAll();
        }

        public Exercise GetById(int entityID)
        {
            return _repository.GetById(entityID);
        }
    }
}
