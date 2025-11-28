using System;
using System.Collections.Generic;

namespace AppFitLife.Domain.Factories
{
    public class ExerciseFactoryProvider
    {
        private readonly Dictionary<string, IExerciseFactory> _factories;

        public ExerciseFactoryProvider()
        {
            _factories = new Dictionary<string, IExerciseFactory>(StringComparer.OrdinalIgnoreCase)
            {
                { "Marathon", new MarathonExerciseFactory() },
                { "MuscleGain", new MuscleGainExerciseFactory() }
            };
        }

        public IExerciseFactory GetFactory(string planType)
        {
            if (string.IsNullOrWhiteSpace(planType))
            {
                throw new ArgumentNullException(nameof(planType), "El tipo de plan es requerido");
            }

            if (!_factories.TryGetValue(planType, out var factory))
            {
                throw new ArgumentException($"Tipo de plan '{planType}' no soportado. Tipos disponibles: {string.Join(", ", _factories.Keys)}");
            }

            return factory;
        }

        public IEnumerable<string> GetAvailablePlanTypes()
        {
            return _factories.Keys;
        }
    }
}