using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Microsoft.Extensions.Configuration.UserSecrets;
using PracticeCode.Models;
using PracticeCode.Services;

namespace PracticeCode.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UserController : ControllerBase
    {
        private readonly UserService _service;
        public UserController(UserService service)
        {
            _service = service;
        }

        [HttpPost("seed")]
        public IActionResult Add()
        {
            _service.Add();
            return Ok();
        }

        [HttpPost]
        public IActionResult Create([FromBody] CreateUserDto dto)
        {
            var newId = _service.Create(dto);
            return CreatedAtAction(nameof(GetById), new { userId = newId }, new { userId = newId, dto.Name, dto.Email, dto.IsFemale, dto.Birthday });
        }

        [HttpGet]
        public IActionResult GetUsers()
        {
            var data = _service.GetUsers();
            return Ok(data);
        }

        [HttpGet("{userId}")]
        public IActionResult GetById(string userId)
        {
            var user = _service.GetById(userId);
            return user is null ? NotFound() : Ok(user);
        }

        [HttpPut("{userId}")]
        public IActionResult Update(string userId, [FromBody] UpdateUserDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.Name) || string.IsNullOrWhiteSpace(dto.Email))

                return BadRequest("Name and Email are required.");

            var ok = _service.Update(userId, dto.Name, dto.Email);
            if (!ok) return NotFound();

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
