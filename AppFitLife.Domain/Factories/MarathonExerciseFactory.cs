using System;
using System.Collections.Generic;

namespace AppFitLife.Domain.Factories
{
    public class MarathonExerciseFactory : IExerciseFactory
    {
        public string GetPlanType() => "Marathon";

        public List<Exercise> CreateExercises(Guid exercisePlanId, DateOnly trainingDay)
        {
            var baseDateTime = trainingDay.ToDateTime(TimeOnly.MinValue);
            
            return new List<Exercise>
            {
                new Exercise
                {
                    Id = Guid.NewGuid(),
                    Name = "Calentamiento - Trote Suave",
                    Description = "10 minutos de trote suave para preparar músculos y articulaciones",
                    StartTime = baseDateTime.AddHours(6),
                    ExercisePlanId = exercisePlanId,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new Exercise
                {
                    Id = Guid.NewGuid(),
                    Name = "Carrera de Ritmo Constante",
                    Description = "30-45 minutos de carrera a ritmo moderado (zona 2-3). Mantener una velocidad constante que permita conversar",
                    StartTime = baseDateTime.AddHours(6).AddMinutes(10),
                    ExercisePlanId = exercisePlanId,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new Exercise
                {
                    Id = Guid.NewGuid(),
                    Name = "Intervalos de Velocidad",
                    Description = "5x800m a ritmo de carrera objetivo con 2 minutos de recuperación entre series",
                    StartTime = baseDateTime.AddHours(7),
                    ExercisePlanId = exercisePlanId,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new Exercise
                {
                    Id = Guid.NewGuid(),
                    Name = "Estiramientos para Corredores",
                    Description = "15 minutos de estiramientos enfocados en piernas: cuádriceps, isquiotibiales, pantorrillas y flexores de cadera",
                    StartTime = baseDateTime.AddHours(7).AddMinutes(30),
                    ExercisePlanId = exercisePlanId,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new Exercise
                {
                    Id = Guid.NewGuid(),
                    Name = "Fortalecimiento de Core",
                    Description = "Plancha frontal (3x1min), plancha lateral (3x45seg cada lado), y ejercicios de estabilidad para prevenir lesiones",
                    StartTime = baseDateTime.AddHours(7).AddMinutes(45),
                    ExercisePlanId = exercisePlanId,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                }
            };
        }
    }
}