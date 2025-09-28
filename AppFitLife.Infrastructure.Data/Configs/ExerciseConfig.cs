using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AppFitLife.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AppFitLife.Infrastructure.Data.Configs
{
    public class ExerciseConfig : IEntityTypeConfiguration<Exercise>
    {
        public void Configure(EntityTypeBuilder<Exercise> builder)
        {
            builder.ToTable("Exercises");
            builder.HasKey(e => e.Id);


            builder.HasOne<ExercisePlan>()
           .WithMany(ep => ep.Exercises)             
           .HasForeignKey(e => e.ExercisePlanId);
        }
    }
}
