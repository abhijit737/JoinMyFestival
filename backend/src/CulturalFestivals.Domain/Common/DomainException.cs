namespace CulturalFestivals.Domain.Common;

public abstract class DomainException(string message, string errorCode) : Exception(message)
{
    public string ErrorCode { get; } = errorCode;
}

public sealed class NotFoundException(string entityName, object key)
    : DomainException($"{entityName} ({key}) was not found.", "NOT_FOUND");

public sealed class ConflictException(string message)
    : DomainException(message, "CONFLICT");

public sealed class ForbiddenException(string message = "You do not have permission to perform this action.")
    : DomainException(message, "FORBIDDEN");

public sealed class BusinessRuleException(string message)
    : DomainException(message, "BUSINESS_RULE_VIOLATION");
