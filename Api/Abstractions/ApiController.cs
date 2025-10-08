using Domain.Enums;
using Domain.Shared;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api.Abstractions
{
    [ApiController]
    public class ApiController : ControllerBase
    {
        protected readonly IMediator Mediator;

        protected ApiController(IMediator mediator)
        {
            Mediator = mediator;
        }
        protected IActionResult HandleResult(Result result)
        {
            if (result.IsSuccess)
            {
                return Ok(result);
            }
            else if (result.Error.ErrorType is ErrorType.Validation)
            {
                return BadRequest(result);
            }

            return HandleError(result.Error);
        }

        protected IActionResult HandleResult<TValue>(Result<TValue> result)
        {
            if (result.IsSuccess)
            {
                return Ok(result);
            }
            else if (result.Error.ErrorType is ErrorType.Validation)
            {
                return BadRequest(result);
            }

            return HandleError(result.Error);
        }
        protected IActionResult HandleError(Error error)
        {
            var statusCode = error.ErrorType switch
            {
                ErrorType.NotFound => 404,
                ErrorType.Conflict => 409,
                ErrorType.Validation => 400,
                ErrorType.Unauthorized => 401,
                ErrorType.Forbidden => 403,
                ErrorType.BadRequest => 400,
                ErrorType.InternalServerError => 500,
                ErrorType.ServiceUnavailable => 503,
                ErrorType.TooManyRequests => 429,
                ErrorType.UnProcessableEntity => 422,
                _ => 500
            };
            return Problem(statusCode: statusCode, title: error.Code, detail: error.Description);
        }
    }
}
