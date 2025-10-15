using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Microsoft.Extensions.Configuration.UserSecrets;
using PracticeCode.Models;
using PracticeCode.Services;

namespace PracticeCode.Controllers
{
    [ApiController]
    [Route("[controller]")] 
    public class UserController : ControllerBase //base class for API controllers (Ok, NotFound, BadRequest ...)
    {
        private readonly UserService _service;
        private readonly IConfiguration _config;
        public UserController(UserService service, IConfiguration config)
        {
            _service = service;
            _config = config;
        }

        [HttpPost("seed")]
        public IActionResult Add() //IActionResult defines the return type (HTTP response)
        {
            _service.Add();
            return Ok();
        }

        [HttpPost]
        public IActionResult Create([FromBody] SignupDto dto) //accepts JSON body and tells the ASP.NET core to map it to dto
        {
            var newId = _service.Create(dto);
            if (!_service.Create(dto))
                return Conflict("Email already exists!");

            return Ok("Signup successful!");
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginDto dto)
        {
            var user = _service.Login(dto);
            if (user == null)
                return Unauthorized("Invalid email or password.");

            var token = _service.GenerateJwtToken(user, _config);

            return Ok(new
            {
                message = "Login Sucessful!",
                token,
                user = new { user.UserId, user.Name, user.Email, user.Role }
            });
        }


        [HttpGet]
        public IActionResult GetUsers() 
        {
            var data = _service.GetUsers();
            return Ok(data);
        }

        [HttpGet("by-id{userId}")]
        public IActionResult GetById(string userId)
        {
            var user = _service.GetById(userId);
            return user is null ? NotFound() : Ok(user);
        }

        [HttpGet("by-email")]
        public IActionResult GetByEmail(string Email)
        {
            var user = _service.GetByEmail(Email);
            return user is null ? NotFound() : Ok(user);
        }

        [HttpPut("{userId}")]
        public IActionResult Update(string userId, [FromBody] UpdateUserDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.Name) || string.IsNullOrWhiteSpace(dto.Email))

                return BadRequest("Name and Email are required.");

            var ok = _service.Update(userId, dto.Name, dto.Email);
            if (!ok) return Conflict("Email already in use or user not found!");

            return NoContent();

        }

        [HttpDelete("{userId}")]

        public IActionResult DeleteUser(string userId)
        {
            var ok = _service.DeleteUser(userId);
            if (!ok) return NotFound();
            return NoContent();

        }

        [HttpGet("females")]
        public async Task<IActionResult> GetFemales(CancellationToken ct)
        {
            var data = await _service.GetFemale(ct);
            return Ok(data);
        }

        [HttpGet("sorted-by-age")]

        public async Task<IActionResult> SortByAge([FromQuery] string order = "oldest", CancellationToken ct = default)
        {
            bool oldestFirst = !string.Equals(order, "youngest", StringComparison.OrdinalIgnoreCase);
            var data = await _service.SortByAge(oldestFirst, ct);
            return Ok(data);
        }
        
            }
}
