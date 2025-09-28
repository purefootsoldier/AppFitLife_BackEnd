using AppFitLife.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppFitLife.Infrastructure.Data.Configs
{
    public class ExercisePlanConfig : IEntityTypeConfiguration<ExercisePlan>
    {
        public void Configure(EntityTypeBuilder<ExercisePlan> builder)
        {
            builder.ToTable("ExercisePlans");
            builder.HasKey(exercisePlan => exercisePlan.Id);

            builder.HasMany(exercisePlan => exercisePlan.Exercises)
            .WithOne()
            .HasForeignKey(exercise => exercise.ExercisePlanId);
        }
    }
}
