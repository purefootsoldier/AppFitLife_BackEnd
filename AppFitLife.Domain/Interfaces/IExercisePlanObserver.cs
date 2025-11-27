using System;

namespace AppFitLife.Domain.Interfaces
{
    public interface IExercisePlanObserver
    {
        void OnExercisePlanStatusChanged(ExercisePlan plan);
    }
}