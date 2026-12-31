namespace SkillBridge.Domain.Primitives;

public class Error
{
    public ErrorType Type { get; }
    public string Code { get; } // used by front end to map the front end enums/const 
    public string Message { get; }

    public int StatusCode => Type switch
    {
        ErrorType.Validation => 400,
        ErrorType.Unauthorized => 401,
        ErrorType.Forbidden => 403,
        ErrorType.NotFound => 404,
        ErrorType.Conflict => 409,
        ErrorType.BadRequest => 400,
        _ => 500
    };

    public string Title => Type switch
    {
        ErrorType.Validation => "Validation Error",
        ErrorType.Unauthorized => "Unauthorized",
        ErrorType.Forbidden => "Forbidden",
        ErrorType.NotFound => "Not Found",
        ErrorType.Conflict => "Conflict",
        ErrorType.BadRequest => "Bad Request",
        _ => "Internal Server Error"
    };

    public Error(ErrorType type, string code, string message)
    {
        Type = type;
        Code = code;
        Message = message;
    }

    public static Error ValueRequired(string property) =>
        new(ErrorType.Validation, "VALUE_REQUIRED", $"{property} is required.");

    public static Error ValueInvalid(string property, string? message = null) =>
        new(ErrorType.Validation, "VALUE_INVALID", $"{property} is invalid. {message}");

    public static Error ValueAlreadyExists(string property, string propertyValue) =>
        new(ErrorType.Conflict, "VALUE_ALREADY_EXISTS", $"{property}: '{propertyValue}' already exists.");

    public static Error NotFound(string property, string propertyValue) =>
        new(ErrorType.NotFound, "NOT_FOUND", $"{property}: '{propertyValue}' not found.");

    public static Error EmailVerified(string property, string propertyValue) =>
        new(ErrorType.Conflict, "ALREADY_VERIFIED", $"{property}: '{propertyValue}' is already verified please log in");

    public static Error Unauthorized() =>
        new(ErrorType.Unauthorized, "UN_AUTHORIZED", "You are not authorized to access this resource. Please log in");

    public static Error Forbidden() =>
        new(ErrorType.Forbidden, "FORBIDDEN", "You do not have permission to access this resource");

    public static Error BadRequest(string message) =>
        new(ErrorType.BadRequest, "BAD_REQUEST", message);

    public static Error ImageUploadFailed() => BadRequest("Image upload failed. Please try again later.");

    public static Error InternalServerError(string message) =>
        new(ErrorType.InternalError, "INTERNAL_SERVER_ERROR", message);

    public static Error BusinessRuleViolation(string message) =>
        new(ErrorType.BadRequest, "BUSINESS_RULE_VIOLATION", message);
}
