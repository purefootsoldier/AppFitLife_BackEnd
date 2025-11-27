using AppFitLife.Domain;
using AppFitLife.Domain.Interfaces;
using System.Collections.Generic;

namespace AppFitLife.Application.Services
{
    public class ExercisePlanStatusNotifier
    {
        private readonly List<IExercisePlanObserver> _observers = new();

        public void Attach(IExercisePlanObserver observer) => _observers.Add(observer);
        public void Detach(IExercisePlanObserver observer) => _observers.Remove(observer);

        public void Notify(ExercisePlan plan)
        {
            foreach (var observer in _observers)
                observer.OnExercisePlanStatusChanged(plan);
        }
    }
}