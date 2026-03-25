using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebAPIBlog.Core.Services.Interfaces;

namespace WebAPIBlog.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _auth;

        public AuthController(IAuthService auth)
        {
            _auth = auth;
        }

        [HttpPost("login")]
        public IActionResult Login(string username, string password)
        {
            var user = _auth.Login(username, password);

            if (user == null)
                return Unauthorized("Fel användarnamn eller lösenord");

            return Ok(new
            {
                user.UserId,
                user.UserName,
                user.Email
            });
        }

        [HttpPost("register")]
        public IActionResult Register(string userName, string email, string password)
        {
            var user = _auth.Register(userName, email, password);

            if (user == null)
                return BadRequest("Användaren finns redan");

            return Ok(new
            {
                user.UserId,
                user.UserName,
                user.Email
            });
        }
    }
}
