using Domain.Enums;

namespace Domain.Shared
{
    public record Error(string Code, ErrorType ErrorType, string Description = "")
    {
        public static readonly Error None = new Error(string.Empty, ErrorType.None);

        public static Error CreateError(string code, ErrorType errorType)
        {
            return new(code, errorType);
        }

        public static Error NotFound(string code = "Application.NotFound") =>
        new Error(code, ErrorType.NotFound);

        public static Error Conflict(string code = "Application.Conflict") =>
            new Error(code, ErrorType.Conflict);

        public static Error Validation(string description = "", string code = "Application.Validation") =>
            new Error(code, ErrorType.Validation, description);

        public static Error Unauthorized(string code = "Application.Unauthorized") =>
            new Error(code, ErrorType.Unauthorized);

        public static Error Forbidden(string code = "Application.Forbidden") =>
            new Error(code, ErrorType.Forbidden);

        public static Error BadRequest(string code = "Application.BadRequest") =>
            new Error(code, ErrorType.BadRequest);

        public static Error InternalServerError(string description, string code = "Application.InternalServerError") =>
            new Error(code, ErrorType.InternalServerError, description);

        public static Error ServiceUnavailable(string code = "Application.ServiceUnavailable") =>
            new Error(code, ErrorType.ServiceUnavailable);

        public static Error TooManyRequests(string code = "Application.TooManyRequests") =>
            new Error(code, ErrorType.TooManyRequests);

        public static Error UnprocessableEntity(string code = "Application.UnprocessableEntity") =>
            new Error(code, ErrorType.UnProcessableEntity);
    }
}
