using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using AppFitLife.Application.DTOs;
using AppFitLife.Application.Services;
using AppFitLife.Infrastructure.Data.Contexts;
using AppFitLife.Infrastructure.Data.Repositories;

namespace AppFitLife.Infraestructure.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ExercisePlanFactoryController : ControllerBase
    {
        private readonly dbContext db;

        public ExercisePlanFactoryController(dbContext database)
        {
            db = database;
        }

        private ExercisePlanFactoryService CreateFactoryService()
        {
            var planRepository = new ExercisePlanRepository(db);
            var exerciseRepository = new ExerciseRepository(db);
            return new ExercisePlanFactoryService(planRepository, exerciseRepository);
        }

        // GET: api/ExercisePlanFactory/types
        [HttpGet("types")]
        public ActionResult<IEnumerable<string>> GetAvailablePlanTypes()
        {
            var service = CreateFactoryService();
            return Ok(service.GetAvailablePlanTypes());
        }

        // POST: api/ExercisePlanFactory
        [HttpPost]
        public ActionResult<ResponseExercisePlanDto> CreatePlanWithExercises([FromBody] CreateExercisePlanWithTypeDto dto)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null)
                return Forbid();

            if (dto.UserId.ToString() != userIdClaim)
                return Forbid();

            try
            {
                var service = CreateFactoryService();
                var createdPlan = service.CreatePlanWithExercises(
                    dto.PlanType,
                    dto.Name,
                    dto.Description,
                    dto.TrainingDay,
                    dto.UserId
                );

                var response = new ResponseExercisePlanDto
                {
                    id = createdPlan.Id,
                    Name = createdPlan.Name,
                    Description = createdPlan.Description,
                    TrainingDay = createdPlan.TrainingDay,
                    Exercises = createdPlan.Exercises?.Select(e => new GetExerciseDto
                    {
                        id = e.Id,
                        Name = e.Name,
                        Description = e.Description,
                        StartTime = e.StartTime
                    }).ToList() ?? new List<GetExerciseDto>()
                };

                return Ok(response);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Error al crear el plan de ejercicios", details = ex.Message });
            }
        }
    }
}