using AppFitLife.Application.Interfaces;
using AppFitLife.Domain;
using AppFitLife.Domain.Factories;
using AppFitLife.Domain.Interfaces.Repositories;
using System;
using System.Collections.Generic;

namespace AppFitLife.Application.Services
{
    public class ExercisePlanFactoryService
    {
        private readonly IBaseRepository<ExercisePlan, Guid> _planRepository;
        private readonly IBaseRepository<Exercise, Guid> _exerciseRepository;
        private readonly ExerciseFactoryProvider _factoryProvider;

        public ExercisePlanFactoryService(
            IBaseRepository<ExercisePlan, Guid> planRepository,
            IBaseRepository<Exercise, Guid> exerciseRepository)
        {
            _planRepository = planRepository;
            _exerciseRepository = exerciseRepository;
            _factoryProvider = new ExerciseFactoryProvider();
        }

        public ExercisePlan CreatePlanWithExercises(string planType, string name, string description, DateOnly trainingDay, Guid userId)
        {
            if (string.IsNullOrWhiteSpace(planType))
            {
                throw new ArgumentNullException(nameof(planType), "El tipo de plan es requerido");
            }

            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentNullException(nameof(name), "El nombre del plan es requerido");
            }

            // Obtener la factory correspondiente
            var factory = _factoryProvider.GetFactory(planType);

            // Crear el plan de ejercicios
            var exercisePlan = new ExercisePlan
            {
                Id = Guid.NewGuid(),
                Name = $"{name} - {factory.GetPlanType()}",
                Description = description,
                TrainingDay = trainingDay,
                UserId = userId,
                Status = ExercisePlanStatus.Pendiente,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            // Guardar el plan
            var createdPlan = _planRepository.Create(exercisePlan);
            _planRepository.SaveChanges();

            // Generar ejercicios usando la factory
            var exercises = factory.CreateExercises(createdPlan.Id, trainingDay);

            // Guardar cada ejercicio
            foreach (var exercise in exercises)
            {
                _exerciseRepository.Create(exercise);
            }
            _exerciseRepository.SaveChanges();

            // Asignar los ejercicios al plan
            createdPlan.Exercises = exercises;

            return createdPlan;
        }

        public IEnumerable<string> GetAvailablePlanTypes()
        {
            return _factoryProvider.GetAvailablePlanTypes();
        }
    }
}