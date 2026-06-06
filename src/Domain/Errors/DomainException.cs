namespace Domain.Errors;

public class DomainException(string message) : Exception(message)
{
    public string Code { get; init; } = "DOMAIN_ERROR";
}

public sealed class NotFoundException(string message) : DomainException(message)
{
    public new string Code { get; } = "NOT_FOUND";
}

public sealed class DuplicateException(string message) : DomainException(message)
{
    public new string Code { get; } = "DUPLICATE";
}

public sealed class UnauthorizedException(string message) : DomainException(message)
{
    public new string Code { get; } = "UNAUTHORIZED";
}
