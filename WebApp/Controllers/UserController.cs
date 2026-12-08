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
        public IActionResult Login(LoginDTO request)
        {
            var loginResponse = _userService.Login(request.Email,request.Password);
            return Ok(loginResponse);
        }

        [HttpGet("display-all-users")]
        public IActionResult DisplayAllUsers()
        {
            var users = _userService.DisplayAllUsers();
            return Ok(users);
        }

        [HttpPost("forget-password")]
        public IActionResult ForgetPassword(ForgetPasswordDTO request)
        {
            var resetResponse = _userService.forgetPassword(request.Email, request.NewPassword);
            return Ok(resetResponse);
        }

    }
}
