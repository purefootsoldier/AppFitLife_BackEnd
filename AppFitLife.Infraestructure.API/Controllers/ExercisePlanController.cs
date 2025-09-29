using Microsoft.AspNetCore.Authorization;
using AppFitLife.Application.Services;
using AppFitLife.Domain;
using AppFitLife.Infrastructure.Data.Contexts;
using AppFitLife.Infrastructure.Data.Repositories;
using Microsoft.AspNetCore.Mvc;
using AppFitLife.Application.DTOs;
using System.Security.Claims;

namespace AppFitLife.Infraestructure.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ExercisePlanController : ControllerBase
    {
        ExercisePlanService createService()
        {
            dbContext db = new dbContext();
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
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null || value.UserId.ToString() != userIdClaim)
                return Forbid();

            var service = createService();
            var entity = new ExercisePlan
            {
                Name = value.Name,
                Description = value.Description,
                TrainingDay = value.TrainingDay,
                UserId = value.UserId
            };
            var created = service.Create(entity);
            var dto = new CreateExercisePlanDto
            {
                Name = created.Name,
                Description = created.Description,
                TrainingDay = created.TrainingDay,
                UserId = created.UserId
            };
            return CreatedAtAction(nameof(Get), new { id = dto.UserId }, dto);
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
                UserId = value.UserId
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

            // Get current user ID from JWT claims
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null || plan.UserId.ToString() != userIdClaim)
                return Forbid();

            service.Delete(id);
            return NoContent();
        }
    }
}
