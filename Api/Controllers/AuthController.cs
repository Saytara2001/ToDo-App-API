using Api.Abstractions;
using Application.Features.Auth.Commands.Login;
using Application.Features.Auth.Commands.Register;
using Application.Features.Auth.DTOs.Login;
using Application.Features.Auth.DTOs.Register;
using Application.Features.Auth.Queries;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ApiController
    {
        private readonly ILogger<AuthController> _logger;

        public AuthController(IMediator mediator, ILogger<AuthController> logger) : base(mediator)
        {
            _logger = logger;
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
                return BadRequest("Email and password are required");

            var command = new LoginCommand(request.Email, request.Password);

            var result = await Mediator.Send(command, cancellationToken);

            return HandleResult(result);
        }

        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDto request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
                return BadRequest("Email and password are required");

            var command = new RegisterCommand(
                request.FirstName,
                request.LastName,
                request.Email,
                request.Password,
                request.ProfileImageUrl
                );

            var result = await Mediator.Send(command, cancellationToken);

            return HandleResult(result);
        }

        [HttpGet("profile")]
        [Authorize]
        public async Task<IActionResult> GetProfile(CancellationToken cancellationToken)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out var parsedUserId))
                return Unauthorized("Invalid token");

            var query = new GetUserProfileQuery(parsedUserId);

            var result = await Mediator.Send(query, cancellationToken);

            return HandleResult(result);
        }

        [HttpGet("test-auth")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        public IActionResult TestAuth()
        {
            _logger.LogInformation("Test auth endpoint called");

            if (User.Identity?.IsAuthenticated == true)
            {
                _logger.LogInformation("User is authenticated");
                var claims = User.Claims.Select(c => new { c.Type, c.Value }).ToList();
                _logger.LogInformation("Claims: {@Claims}", claims);

                var roles = User.Claims.Where(c => c.Type == "role").Select(c => c.Value).ToList();
                _logger.LogInformation("Roles: {@Roles}", roles);


                return Ok(new
                {
                    IsAuthenticated = true,
                    Username = User.Identity.Name,
                    Claims = claims,
                    Roles = roles,
                });
            }
            else
            {
                _logger.LogWarning("User is not authenticated");
                return Unauthorized(new { message = "Not authenticated" });
            }
        }
    }
}
