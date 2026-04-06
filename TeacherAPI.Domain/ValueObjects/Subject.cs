using TeacherAPI.Domain.Exceptions;

namespace TeacherAPI.Domain.ValueObjects;

public sealed class Subject
{
    private readonly string _value;

    public string Value => _value;

    public Subject(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainException("Subject is required.");
        }

        _value = value.Trim();
    }

    public override string ToString() => _value;
}