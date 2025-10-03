using Microsoft.AspNetCore.Mvc;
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
    }
}
