using AppFitLife.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AppFitLife.Domain
{
    public enum ExercisePlanStatus
    {
        Pendiente,
        Completado,
        Atrasado
    }

    public class ExercisePlan
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public string Name { get; set; } = null!;

        [Required]
        public string Description { get; set; } = null!;

        public DateOnly TrainingDay { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        [Required]
        public ExercisePlanStatus Status { get; set; } = ExercisePlanStatus.Pendiente;

        [Required]
        [ForeignKey(nameof(User))]
        public Guid UserId { get; set; }

        public List<Exercise>? Exercises { get; set; }

        public User User { get; set; } = null!;

        
    }
}
