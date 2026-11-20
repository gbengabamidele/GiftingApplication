using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Service.Contract;
using Service.DTO;

namespace Giftingplatfrom.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        IUserService _userService;
        public UserController(IUserService userService)
        {
            _userService = userService;

        }

        [HttpPost("create-user")]
        public IActionResult CreateUser( UserDTO user)
        {
            var createdUser = _userService.CreateUser(user);
            return Ok(createdUser);
        }

        [HttpPost("login")]
        public IActionResult Login(string email, string password)
        {
            var loginResponse = _userService.Login(email, password);
            return Ok(loginResponse);
        }

        [HttpGet("display-all-users")]
        public IActionResult DisplayAllUsers()
        {
            var users = _userService.DisplayAllUsers();
            return Ok(users);
        }

        [HttpPost("forget-password")]
        public IActionResult ForgetPassword(string email, string newPassword)
        {
            var resetResponse = _userService.forgetPassword(email, newPassword);
            return Ok(resetResponse);
        }

    }
}
