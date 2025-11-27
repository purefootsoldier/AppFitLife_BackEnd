using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using AppFitLife.Domain;
using AppFitLife.Infrastructure.Data.Repositories;
using AppFitLife.Infrastructure.Data.Contexts;
using AppFitLife.Application.Services;
using AppFitLife.Application.DTOs;

namespace AppFitLife.Infraestructure.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ExerciseController : ControllerBase
    {
        private readonly dbContext db;

        public ExerciseController(dbContext database)
        {
            db = database;
        }
        ExerciseService CreateService()
        {
            ExerciseRepository repository = new ExerciseRepository(db);
            ExerciseService service = new ExerciseService(repository);
            return service;
        }

        ExercisePlanRepository CreatePlanRepository()
        {
            return new ExercisePlanRepository(db);
        }

        // GET: api/Exercise?planId=...
        [HttpGet]
        public ActionResult<List<GetExerciseDto>> Get([FromQuery] Guid planId)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null)
                return Forbid();

            var planRepo = CreatePlanRepository();
            var plan = planRepo.GetById(planId);
            if (plan == null)
                return NotFound();
            if (plan.UserId.ToString() != userIdClaim)
                return Forbid();

            var service = CreateService();
            return Ok(service.GetAllById(planId));
        }

        // POST api/Exercise
        [HttpPost]
        public ActionResult Post([FromBody] CreateExerciseDto exercise)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null)
                return Forbid();

            var planRepo = CreatePlanRepository();
            var plan = planRepo.GetById(exercise.ExercisePlanId);
            if (plan == null)
                return NotFound();
            if (plan.UserId.ToString() != userIdClaim)
                return Forbid();

            var service = CreateService();
            var newExercise = new Exercise
            {
                Id = Guid.NewGuid(),
                Name = exercise.Name,
                Description = exercise.Description,
                StartTime = exercise.StartTime,
                ExercisePlanId = exercise.ExercisePlanId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            service.Create(newExercise);
            return Ok("Ejercicio anadido satisfactoriamente");
        }

        // PUT api/Exercise/5
        [HttpPut("{id}")]
        public ActionResult Put(Guid id, [FromBody] CreateExerciseDto exercise)
        {
            if (exercise == null)
                return BadRequest();

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null)
                return Forbid();

            var service = CreateService();
            var existingExercise = service.GetById(id);
            if (existingExercise == null)
                return NotFound();

            var planRepo = CreatePlanRepository();
            var plan = planRepo.GetById(existingExercise.ExercisePlanId);
            if (plan == null)
                return NotFound();
            if (plan.UserId.ToString() != userIdClaim)
                return Forbid();

            existingExercise.Name = exercise.Name;
            existingExercise.Description = exercise.Description;
            existingExercise.StartTime = exercise.StartTime;

            service.Update(existingExercise);
            return Ok("Ejercicio actualizado satisfactoriamente");
        }

        // DELETE api/Exercise/5
        [HttpDelete("{id}")]
        public ActionResult Delete(Guid id)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null)
                return Forbid();

            var service = CreateService();
            var exercise = service.GetById(id);
            if (exercise == null)
                return NotFound();

            var planRepo = CreatePlanRepository();
            var plan = planRepo.GetById(exercise.ExercisePlanId);
            if (plan == null)
                return NotFound();
            if (plan.UserId.ToString() != userIdClaim)
                return Forbid();

            service.Delete(id);
            return Ok("Ejercicio eliminado satisfactoriamente");
        }
    }
}
