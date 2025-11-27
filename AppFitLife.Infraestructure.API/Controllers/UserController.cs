using AppFitLife.Application.DTOs;
using AppFitLife.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AppFitLife.Infrastructure.Data.Contexts;
using AppFitLife.Infrastructure.Data.Repositories;

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AppFitLife.Application.Services;
using AppFitLife.Infrastructure.Data.Utils;
using Microsoft.Extensions.Configuration;

namespace AppFitLife.Infraestructure.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly dbContext db;
        private readonly IConfiguration _config;

        public UserController(IConfiguration config, dbContext database)
        {
            _config = config;
            db = database;
        }

        private AuthService CreateService()
        {
            UserRepository repository = new UserRepository(db);
            AuthService service = new AuthService(repository);
            return service;
        }

        // GET: api/User
        [Authorize]
        [HttpGet]
        public ActionResult<List<User>> Get()
        {
            var service = CreateService();
            return Ok(service.GetAll());
        }

        // GET: api/User/{id}
        [Authorize]
        [HttpGet("{id}")]
        public ActionResult<User> Get(Guid id)
        {
            var service = CreateService();
            var user = service.GetById(id);
            if (user == null)
                return NotFound();
            return Ok(user);
        }

        // POST: api/User/register
        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<ActionResult<User>> Register([FromBody] UserRegisterDto registerDto)
        {
            var service = CreateService();
            var user = new User
            {
                Email = registerDto.Email,
                FirstName = registerDto.FirstName,
                LastName = registerDto.LastName,
                Password = System.Text.Encoding.UTF8.GetBytes(registerDto.Password),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            await service.Register(user);
            return CreatedAtAction(nameof(Get), new { id = user.Id }, user);
        }

        // POST: api/User/login
        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<ActionResult<JwtResponseDto>> Login([FromBody] UserLoginDto loginDto)
        {
            var service = CreateService();
            var passwordBytes = System.Text.Encoding.UTF8.GetBytes(loginDto.Password);
            var user = await service.Login(loginDto.Email, passwordBytes);
            if (user == null)
                return Unauthorized("Invalid credentials");

            var token = JwtTokenGenerator.GenerateToken(user, _config);
            var expires = DateTime.UtcNow.AddMinutes(double.Parse(_config["Jwt:ExpiresInMinutes"]!));
            return Ok(new JwtResponseDto { Token = token, Expires = expires });
        }

        // PUT: api/User/{id}
        [Authorize]
        [HttpPut("{id}")]
        public ActionResult Update(Guid id, [FromBody] User user)
        {
            if (user == null)
                return BadRequest();
            var service = CreateService();
            var existing = service.GetById(id);
            if (existing == null)
                return NotFound();
            service.Update(user);
            return Ok("User updated successfully");
        }

        // DELETE: api/User/{id}
        [Authorize]
        [HttpDelete("{id}")]
        public ActionResult Delete(Guid id)
        {
            var service = CreateService();
            service.Delete(id);
            return Ok("User deleted successfully");
        }
    }
}