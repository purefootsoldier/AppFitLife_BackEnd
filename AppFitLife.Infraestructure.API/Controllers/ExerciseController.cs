using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860
using AppFitLife.Domain;
using AppFitLife.Application.Interfaces.Services;
using AppFitLife.Infrastructure.Data.Repositories;
using AppFitLife.Infrastructure.Data.Contexts;

namespace AppFitLife.Infraestructure.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExerciseController : ControllerBase
    {

        ExerciseService CreateService() { 
            dbContext db = new dbContext();
            ExerciseRepository repository = new ExerciseRepository(db);
            ExerciseService service = new ExerciseService(repository);
            return service;
        }
        // GET: api/<ExerciseController>
        [HttpGet]
        public ActionResult<List<Exercise>> Get()
        {
            var service = CreateService();
            return Ok(service.GetAll());
        }

        // GET api/<ExerciseController>/5
        [HttpGet("{id}")]
        public ActionResult<Exercise> Get(Guid id)
        {
            var service = CreateService();
            var exercises = service.GetAllById(id);
            if (exercises == null)
            {
                return NotFound();
            }
            
            return Ok(exercises);
        }

        // POST api/<ExerciseController>
        [HttpPost]
        public ActionResult Post([FromBody] Exercise exercise)
        {
            var service = CreateService();
            service.Create(exercise);
            return Ok("Ejercicio anadido satisfactoriamente");
        }

        // PUT api/<ExerciseController>/5
        [HttpPut("{id}")]
        public ActionResult Put(Guid id, [FromBody] Exercise exercise)
        {
            if (exercise == null)
            {
                return BadRequest();
            }

            var service = CreateService();
            var existingExercise = service.GetById(id);
            if (existingExercise == null)
            {
                return NotFound();
            }

            service.Update(exercise);
            return Ok("Ejercicio actualizado satisfactoriamente");
        }

        // DELETE api/<ExerciseController>/5
        [HttpDelete("{id}")]
        public ActionResult Delete(Guid id)
        {
            var service = CreateService();
            service.Delete(id);
            return Ok("Ejercicio eliminado satisfactoriamente");
        }
    }
}
