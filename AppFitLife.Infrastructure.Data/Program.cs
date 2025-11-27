using System;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using AppFitLife.Infrastructure.Data.Contexts;
using AppFitLife.Infrastructure.Data.Services;
using Microsoft.EntityFrameworkCore;

namespace AppFitLife.Infrastructure.Data
{
    public class Program
    {
        static void Main(string[] args)
        {
            var host = Host.CreateDefaultBuilder(args)
                .ConfigureServices((context, services) =>
                {
                    services.AddDbContext<dbContext>(options =>
                        options.UseNpgsql("Host=localhost;Port=5432;Database=FitLife;Username=fitadmin;Password=FitPass-64;"));
                    services.AddHostedService<ExercisePlanStatusBackgroundService>();
                })
                .Build();

            host.Run();
        }
    }
}