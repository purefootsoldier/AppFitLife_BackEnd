using System;
using System.Collections.Generic;

namespace AppFitLife.Domain.Factories
{
    public class MuscleGainExerciseFactory : IExerciseFactory
    {
        public string GetPlanType() => "MuscleGain";

        public List<Exercise> CreateExercises(Guid exercisePlanId, DateOnly trainingDay)
        {
            var baseDateTime = trainingDay.ToDateTime(TimeOnly.MinValue);
            
            return new List<Exercise>
            {
                new Exercise
                {
                    Id = Guid.NewGuid(),
                    Name = "Calentamiento Dinámico",
                    Description = "10 minutos de movilidad articular y activación muscular con banda elástica",
                    StartTime = baseDateTime.AddHours(17),
                    ExercisePlanId = exercisePlanId,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new Exercise
                {
                    Id = Guid.NewGuid(),
                    Name = "Press de Banca",
                    Description = "4 series de 8-10 repeticiones. Ejercicio compuesto para pecho, hombros y tríceps. Descanso 2-3 minutos entre series",
                    StartTime = baseDateTime.AddHours(17).AddMinutes(10),
                    ExercisePlanId = exercisePlanId,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new Exercise
                {
                    Id = Guid.NewGuid(),
                    Name = "Sentadillas con Barra",
                    Description = "4 series de 6-8 repeticiones. Ejercicio fundamental para piernas y glúteos. Mantener la técnica correcta",
                    StartTime = baseDateTime.AddHours(17).AddMinutes(30),
                    ExercisePlanId = exercisePlanId,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new Exercise
                {
                    Id = Guid.NewGuid(),
                    Name = "Peso Muerto",
                    Description = "3 series de 6-8 repeticiones. Trabaja toda la cadena posterior: espalda baja, glúteos, isquiotibiales",
                    StartTime = baseDateTime.AddHours(17).AddMinutes(50),
                    ExercisePlanId = exercisePlanId,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new Exercise
                {
                    Id = Guid.NewGuid(),
                    Name = "Dominadas o Jalones",
                    Description = "4 series de 8-12 repeticiones. Desarrollo de espalda y bíceps. Usar asistencia si es necesario",
                    StartTime = baseDateTime.AddHours(18).AddMinutes(10),
                    ExercisePlanId = exercisePlanId,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new Exercise
                {
                    Id = Guid.NewGuid(),
                    Name = "Press Militar",
                    Description = "3 series de 8-10 repeticiones. Desarrollo de hombros y fuerza superior del cuerpo",
                    StartTime = baseDateTime.AddHours(18).AddMinutes(30),
                    ExercisePlanId = exercisePlanId,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new Exercise
                {
                    Id = Guid.NewGuid(),
                    Name = "Enfriamiento y Estiramiento",
                    Description = "10 minutos de estiramiento estático de todos los grupos musculares trabajados para mejorar recuperación",
                    StartTime = baseDateTime.AddHours(18).AddMinutes(50),
                    ExercisePlanId = exercisePlanId,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                }
            };
        }
    }
}