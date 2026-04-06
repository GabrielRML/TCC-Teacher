using TeacherAPI.Domain.Exceptions;

namespace TeacherAPI.Domain.ValueObjects;

public sealed class Email
{
    private readonly string _value;

    public string Value => _value;

    public Email(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainException("Email is required.");
        }

        var trimmed = value.Trim();
        if (!trimmed.Contains('@') || trimmed.StartsWith('@') || trimmed.EndsWith('@'))
        {
            throw new DomainException("Email format is invalid.");
        }

        _value = trimmed.ToLowerInvariant();
    }

    public override string ToString() => _value;
}