using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebAPIBlog.Core.Services.Interfaces;

namespace WebAPIBlog.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPut("update/{id}")]
        public IActionResult Update(int id, string username, string email, string password, int requestingUserId)
        {
            var success = _userService.Update(id, username, email, password, requestingUserId);

            if (!success)
                return Unauthorized("Du får bara uppdatera dig själv");

            return Ok();
        }

        [HttpDelete("delete/{id}")]
        public IActionResult RemoveUser(int id, int requestingUserId)
        {
            var success = _userService.Delete(id, requestingUserId);

            if (!success)
                return Unauthorized("Du får bara ta bort dig själv");

            return Ok();
        }
    }
}
