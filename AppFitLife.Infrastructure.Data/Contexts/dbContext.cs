using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AppFitLife.Domain;
using AppFitLife.Infrastructure.Data.Configs;
using Microsoft.EntityFrameworkCore;

namespace AppFitLife.Infrastructure.Data.Contexts
{
    public class dbContext : DbContext
    {
        public dbContext(DbContextOptions<dbContext> options) : base(options)
        {
        }

        public DbSet<Exercise> Exercises { get; set; }
        public DbSet<ExercisePlan> ExercisePlans { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=FitLife;Username=fitadmin;Password=FitPass-64;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration(new ExerciseConfig());
            modelBuilder.ApplyConfiguration(new ExercisePlanConfig());
            modelBuilder.ApplyConfiguration(new UserConfig());
        }
    }
}
