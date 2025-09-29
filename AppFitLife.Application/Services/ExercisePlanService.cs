using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AppFitLife.Application.Interfaces;
using AppFitLife.Domain;
using AppFitLife.Domain.Interfaces.Repositories;
using AppUser.Domain;
namespace AppFitLife.Application.Services
{
    public class ExercisePlanService : IBaseService<ExercisePlan, Guid>
    {
        private readonly IBaseRepository<ExercisePlan, Guid> _repository;

        public ExercisePlanService(IBaseRepository<ExercisePlan, Guid> repository)
        {
            _repository = repository;
        }

        public ExercisePlan Create(ExercisePlan entity)
        {
            if (entity == null)
            {
                throw new ArgumentNullException(nameof(entity), " error al crear el plan de ejercicios");
            }

            var resultExercise = _repository.Create(entity);
            _repository.SaveChanges();
            return resultExercise;
        }

        public void Delete(Guid EntityId)
        {
            _repository.Delete(EntityId);
            _repository.SaveChanges();
        }

        public void Update(ExercisePlan entity)
        {
            if (entity == null)
            {
                throw new ArgumentNullException(nameof(entity), " el plan de ejercicios es requerido para ser actualizado");
            }
            _repository.Update(entity);
            _repository.SaveChanges();
        }

        public List<ExercisePlan> GetAll()
        {
            return _repository.GetAll();
        }

        public List<ExercisePlan> GetAllById(Guid id)
        {
            return _repository.GetAllById(id);
        }

        public ExercisePlan GetById(Guid entityID)
        {
            return _repository.GetById(entityID);
        }
    }
}
