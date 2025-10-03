using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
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
        [HttpPost]
        public IActionResult Add()
        {
            _service.Add();
            return Ok();
        }

        [HttpGet]
        public IActionResult GetUsers()
        {
            var data = _service.GetUsers();
            return Ok(data);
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
    }
}
