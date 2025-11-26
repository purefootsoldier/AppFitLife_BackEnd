using System;
using System.ComponentModel.DataAnnotations;
using AppFitLife.Application.DTOs;
namespace AppFitLife.Application.DTOs
{
    public class CreateExercisePlanDto
    {
        [Required]
        public string Name { get; set; } = null!;

        [Required]
        public string Description { get; set; } = null!;

        [Required]
        public DateOnly TrainingDay { get; set; }

        [Required]
        public List<GetExerciseDto> Exercises { get; set; } = new List<GetExerciseDto>();

        [Required]
        public Guid UserId { get; set; }
    }
    public class ResponseExercisePlanDto
    {
        [Required]
        public Guid id { get; set; }

        [Required]
        public string Name { get; set; } = null!;

        [Required]
        public string Description { get; set; } = null!;

        [Required]
        public DateOnly TrainingDay { get; set; }

        public List<GetExerciseDto> Exercises { get; set; } = new List<GetExerciseDto>();
    }
}