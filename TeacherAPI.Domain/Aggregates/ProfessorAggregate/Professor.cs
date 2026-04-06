using TeacherAPI.Domain.Exceptions;
using TeacherAPI.Domain.ValueObjects;

namespace TeacherAPI.Domain.Aggregates.ProfessorAggregate;

public class Professor
{
    private Professor()
    {
    }

    public string Id { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public Subject Subject { get; private set; } = new Subject("Unknown");
    public Email Email { get; private set; } = new Email("unknown@example.com");
    public bool IsActive { get; private set; }
    public DateTime? CreatedAt { get; private set; }

    public static Professor Create(string name, string subject, string email)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Name is required.");
        }

        return new Professor
        {
            Name = name.Trim(),
            Subject = new Subject(subject),
            Email = new Email(email),
            IsActive = true
        };
    }

    public static Professor Rehydrate(
        string id,
        string name,
        string subject,
        string email,
        bool isActive,
        DateTime? createdAt)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            throw new DomainException("Professor id is required.");
        }

        var professor = Create(name, subject, email);
        professor.SetId(id);
        professor.IsActive = isActive;
        professor.CreatedAt = createdAt;
        return professor;
    }

    public void SetId(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            throw new DomainException("Professor id is required.");
        }

        Id = id.Trim();
    }

    public void SetCreatedAt(DateTime createdAt)
    {
        CreatedAt = DateTime.SpecifyKind(createdAt, DateTimeKind.Utc);
    }

    public void Update(string name, string subject, string email, bool isActive)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Name is required.");
        }

        Name = name.Trim();
        Subject = new Subject(subject);
        Email = new Email(email);
        IsActive = isActive;
    }
}