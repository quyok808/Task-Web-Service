using Application.Auth.Dtos.Login;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Shared.Constants;
using Shared.Results;
using System.Net;
using LoginRequest = Application.Auth.Queries.LoginRequest;

namespace API.Controllers.Auth
{
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AuthController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("login")]
        [ProducesResponseType(typeof(ApiResponse<LoginResponse>), (int)AppConstants.StatusCode.OK)]
        [ProducesResponseType(typeof(ApiResponse<LoginResponse>), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var result = await _mediator.Send(request);
            return StatusCode((int)result.StatusCode, result);
        }
    }
}
