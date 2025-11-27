using AppFitLife.Application.Services;
using AppFitLife.Domain;
using AppFitLife.Infrastructure.Data.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using AppFitLife.Infrastructure.Data.Contexts;

namespace AppFitLife.Infrastructure.Data.Services
{
    public class ExercisePlanStatusBackgroundService : BackgroundService
    {
        private readonly ExercisePlanStatusNotifier _notifier;
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<ExercisePlanStatusBackgroundService> _logger;

        public ExercisePlanStatusBackgroundService(IServiceProvider serviceProvider, ILogger<ExercisePlanStatusBackgroundService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
            _notifier = new ExercisePlanStatusNotifier();
            _notifier.Attach(new ExercisePlanEmailObserver());
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using (var scope = _serviceProvider.CreateScope())
                    {
                        var db = scope.ServiceProvider.GetRequiredService<dbContext>();
                        var now = DateOnly.FromDateTime(DateTime.UtcNow);

                        var overduePlans = await db.ExercisePlans
                            .Include(p => p.User)
                            .Where(p => p.Status == ExercisePlanStatus.Pendiente && p.TrainingDay < now)
                            .ToListAsync(stoppingToken);

                        foreach (var plan in overduePlans)
                        {
                            plan.Status = ExercisePlanStatus.Atrasado;
                            plan.UpdatedAt = DateTime.UtcNow;
                        }

                        if (overduePlans.Count > 0)
                        {
                            await db.SaveChangesAsync(stoppingToken);
                            _logger.LogInformation($"{overduePlans.Count} ejercicios marcados como 'Atrasado'.");
                            foreach (var plan in overduePlans)
                            {
                                _notifier.Notify(plan);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error al actualizar planes atrasados");
                }
                
                await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
            }
        }

        public void CheckAndNotify(ExercisePlan plan)
        {
            if (plan.Status == ExercisePlanStatus.Atrasado)
            {
                _notifier.Notify(plan);
            }
        }
    }
}