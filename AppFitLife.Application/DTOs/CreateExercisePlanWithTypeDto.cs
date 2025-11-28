using System;
using System.ComponentModel.DataAnnotations;

namespace AppFitLife.Application.DTOs
{
    public class CreateExercisePlanWithTypeDto
    {
        [Required]
        public string PlanType { get; set; } = null!; // "Marathon" o "MuscleGain"

        [Required]
        public string Name { get; set; } = null!;

        [Required]
        public string Description { get; set; } = null!;

        [Required]
        public DateOnly TrainingDay { get; set; }

        [Required]
        public Guid UserId { get; set; }
    }
}