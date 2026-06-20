using DPSAlumniMVC.Data_Access;
using DPSAlumniMVC.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace DPSAlumniMVC.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegistrationController : ControllerBase
    {
        private readonly IRegistrationRepo _regRepo;
        private readonly IConfiguration _configuration;

        public RegistrationController(IRegistrationRepo registrationRepo, IConfiguration configuration)
        {
            _regRepo = registrationRepo ?? throw new ArgumentNullException(nameof(registrationRepo));
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        }

        [HttpPost("RegisterUser")]
        public IActionResult RegisterUser(User user)
        {
            if (!_regRepo.isEmailAvailabe(user.Email))
            {
                return BadRequest(new { message = "Email is not available!" });
            }

            user.UserType = UserType.USER;
            _regRepo.CreateUser(user);

            return Ok("Account created successfully!");
        }

        [HttpGet("Login")]
        public IActionResult Login(string userName, string password)
        {

            if (_regRepo.AuthenticateUser(userName, password, out User? user))
            {
                if (user != null)
                {
                    var jwtKey = _configuration["Jwt:Key"];
                    var jwtDuration = _configuration["Jwt:Duration"];

                    if (string.IsNullOrEmpty(jwtKey) || string.IsNullOrEmpty(jwtDuration))
                    {
                        return StatusCode(StatusCodes.Status500InternalServerError, new { message = "JWT configuration is missing." });
                    }

                    var jwt = new Jwt(jwtKey, jwtDuration);
                    var token = jwt.GenerateToken(user);

                    return Ok(new { token });
                }
            }

            return Ok("Invalid");
        }
    }
}
