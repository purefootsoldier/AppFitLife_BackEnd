using Microsoft.AspNetCore.Authorization;
using AppFitLife.Application.Services;
using AppFitLife.Domain;
using AppFitLife.Infrastructure.Data.Contexts;
using AppFitLife.Infrastructure.Data.Repositories;
using Microsoft.AspNetCore.Mvc;
using AppFitLife.Application.DTOs;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;

namespace AppFitLife.Infraestructure.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ExercisePlanController : ControllerBase
    {
        private readonly dbContext db;

        public ExercisePlanController(dbContext database)
        {
            db = database;
        }
        ExercisePlanService createService()
        {
            ExercisePlanRepository repository = new ExercisePlanRepository(db);
            ExercisePlanService service = new ExercisePlanService(repository);
            return service;
        }

        // GET: api/ExercisePlan?userId=...
        [HttpGet]
        public ActionResult<List<ResponseExercisePlanDto>> Get([FromQuery] Guid userId)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null || userId.ToString() != userIdClaim)
                return Forbid();

            var service = createService();
            var plans = service.GetAllById(userId);
            var dtos = plans.Select(p => new ResponseExercisePlanDto
            {
                id = p.Id,
                Name = p.Name,
                Description = p.Description,
                TrainingDay = p.TrainingDay,
                Exercises = p.Exercises?.Select(e => new GetExerciseDto
                {
                    id = e.Id,
                    Name = e.Name,
                    Description = e.Description,
                    StartTime = e.StartTime,
                }).ToList() ?? new List<GetExerciseDto>()
            }).ToList();
            return Ok(dtos);
        }

        // POST api/<ExercisePlanController>
        [HttpPost]
        public ActionResult<CreateExercisePlanDto> Post([FromBody] CreateExercisePlanDto value)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                              ?? User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
            if (userIdClaim == null)
                return Forbid();

            if (!Guid.TryParse(userIdClaim, out var userId))
                return Forbid();

            var service = createService();

            var entity = new ExercisePlan
            {
                Name = value.Name,
                Description = value.Description,
                TrainingDay = value.TrainingDay,
                UserId = userId,
                Exercises = value.Exercises?.Select(e => new Exercise
                {
                    Id = e.id == Guid.Empty ? Guid.NewGuid() : e.id,
                    Name = e.Name,
                    Description = e.Description,
                    StartTime = e.StartTime
                }).ToList() ?? new List<Exercise>()
            };
            var created = service.Create(entity);

            var dto = new CreateExercisePlanDto
            {
                Name = created.Name,
                Description = created.Description,
                TrainingDay = created.TrainingDay,
                UserId = created.UserId,
                Exercises = created.Exercises?.Select(e => new GetExerciseDto
                {
                    id = e.Id,
                    Name = e.Name,
                    Description = e.Description,
                    StartTime = e.StartTime
                }).ToList() ?? new List<GetExerciseDto>()
            };

            return CreatedAtAction(nameof(Get), new { userId = dto.UserId }, dto);
        }

        // PUT api/<ExercisePlanController>/5
        [HttpPut("{id}")]
        public IActionResult Put(Guid id, [FromBody] CreateExercisePlanDto value)
        {
            var service = createService();
            var plan = service.GetById(id);
            if (plan == null)
                return NotFound();

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null || plan.UserId.ToString() != userIdClaim || value.UserId.ToString() != userIdClaim)
                return Forbid();

            var entity = new ExercisePlan
            {
                Id = id,
                Name = value.Name,
                Description = value.Description,
                TrainingDay = value.TrainingDay,
                UserId = value.UserId,
                Exercises = value.Exercises?.Select(e => new Exercise
                {
                    Id = e.id == Guid.Empty ? Guid.NewGuid() : e.id,
                    Name = e.Name,
                    Description = e.Description,
                    StartTime = e.StartTime
                }).ToList() ?? new List<Exercise>()
            };
            service.Update(entity);
            return NoContent();
        }

        // DELETE api/<ExercisePlanController>/5
        [HttpDelete("{id}")]
        public IActionResult Delete(Guid id)
        {
            var service = createService();
            var plan = service.GetById(id);
            if (plan == null)
                return NotFound();

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null || plan.UserId.ToString() != userIdClaim)
                return Forbid();

            // Elimina también los ejercicios asociados si tu lógica lo requiere
            service.Delete(id);
            return NoContent();
        }
    }
}
