using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StockSense.Application.Common.Models;
using StockSense.Application.Features.Auth.Commands.Login;
using StockSense.Application.Features.Auth.Commands.Register;

namespace StockSense.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : BaseController
    {
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterCommand command)
        {
            var id = await Sender.Send(command);
            return Ok(ApiResponse<Guid>.SuccessResult(id, "User registered successfully."));
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginCommand command)
        {
            var result = await Sender.Send(command);
            return Ok(ApiResponse<object>.SuccessResult(result, "Login successful."));
        }
    }
}
