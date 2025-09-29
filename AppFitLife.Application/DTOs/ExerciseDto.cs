using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppFitLife.Application.DTOs
{
    public class CreateExerciseDto
    {
        

        [Required]
        public string Name { get; set; } = null!;

        [Required]
        public string Description { get; set; } = null!;

        [Required]
        public DateTime StartTime { get; set; }
        
        [Required]
        public Guid ExercisePlanId { get; set; }
    }
    public class GetExerciseDto
    {
        [Required]
        public Guid id { get; set; }

        [Required]
        public string Name { get; set; } = null!;

        [Required]
        public string Description { get; set; } = null!;

        [Required]
        public DateTime StartTime { get; set; }

        [Required]
        public Guid UserId { get; set; }
    }
}
