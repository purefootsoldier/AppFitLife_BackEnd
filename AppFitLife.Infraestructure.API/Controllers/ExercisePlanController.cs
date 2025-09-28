using AppFitLife.Application.Interfaces.Service;
using AppFitLife.Application.Interfaces.Services;
using AppFitLife.Domain;
using AppFitLife.Infrastructure.Data.Contexts;
using AppFitLife.Infrastructure.Data.Repositories;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace AppFitLife.Infraestructure.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExercisePlanController : ControllerBase
    {
        ExercisePlanService createService()
        {
            dbContext db = new dbContext();
            ExercisePlanRepository repository = new ExercisePlanRepository(db);
            ExercisePlanService service = new ExercisePlanService(repository);
            return service;
        }

        // GET: api/<ExercisePlanController>
        [HttpGet]
        public ActionResult<List<ExercisePlan>> Get()
        {
            var service = createService();
            return Ok(service.GetAll());
        }

        // POST api/<ExercisePlanController>
        [HttpPost]
        public ActionResult<ExercisePlan> Post([FromBody] ExercisePlan value)
        {
            var service = createService();
            var created = service.Create(value);
            return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
        }

        // PUT api/<ExercisePlanController>/5
        [HttpPut("{id}")]
        public void Put(Guid id, [FromBody] ExercisePlan value)
        {
            var service = createService();
            service.Update(value);
        }

        // DELETE api/<ExercisePlanController>/5
        [HttpDelete("{id}")]
        public void Delete(Guid id)
        {
            var service = createService();
            service.Delete(id);
        }
    }
}
