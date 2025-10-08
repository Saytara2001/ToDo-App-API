namespace Domain.Enums
{
    public enum ErrorType
    {
        None = 1,
        NotFound,
        Conflict,
        Validation,
        Unauthorized,
        Forbidden,
        BadRequest,
        InternalServerError,
        ServiceUnavailable,
        TooManyRequests,
        UnProcessableEntity
    }
}
