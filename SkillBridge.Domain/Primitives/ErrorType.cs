namespace SkillBridge.Domain.Primitives;

public enum ErrorType
{
    InternalError = 1,
    Validation,
    NotFound,
    Conflict,
    Unauthorized,
    Forbidden,
    BadRequest
}
