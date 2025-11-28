using System;
using System.Collections.Generic;

namespace AppFitLife.Domain.Factories
{
    public interface IExerciseFactory
    {
        List<Exercise> CreateExercises(Guid exercisePlanId, DateOnly trainingDay);
        string GetPlanType();
    }
}