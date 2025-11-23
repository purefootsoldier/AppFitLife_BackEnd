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
    public class UserConfig : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users");
            builder.HasKey(user => user.Id);
            builder.HasIndex(user => user.Email).IsUnique();
            builder.Property(user => user.FirstName).IsRequired().HasMaxLength(100);
            builder.Property(user => user.LastName).IsRequired().HasMaxLength(100);
            builder.Property(user => user.Email).IsRequired().HasMaxLength(100);
            builder.Property(user => user.Password).IsRequired().HasMaxLength(100);

            // Updated relationship configuration
            builder.HasMany(user => user.ExercisePlans)
                   .WithOne(exercisePlan => exercisePlan.User)
                   .HasForeignKey(exercisePlan => exercisePlan.UserId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
