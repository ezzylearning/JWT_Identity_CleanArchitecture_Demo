using CleanArchitectureIdentityDemo.Application.Users.AuthenticateUser;
using CleanArchitectureIdentityDemo.Application.Users.RegisterUser;

using LiteBus.Commands.Abstractions;

using Microsoft.AspNetCore.Mvc;

namespace CleanArchitectureIdentityDemo.Web.API
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController(
        ICommandMediator commandMediator) : ControllerBase
    {
        //---------------------------------------
        // User Registration Endpoint
        //---------------------------------------

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterUserRequest request)
        {
            var command = new RegisterUserCommand(
                    request.Email,
                    request.Password);


            var result = await commandMediator.SendAsync(command);

            return Ok(result);
        }

        //---------------------------------------
        // Login Endpoint
        //---------------------------------------

        [HttpPost("login")]
        public async Task<IActionResult> Login(AuthenticateUserRequest request)
        {
            var command = new AuthenticateUserCommand(
                    request.Email,
                    request.Password);

            var result = await commandMediator.SendAsync(command);

            return Ok(result);
        }
    }
}
