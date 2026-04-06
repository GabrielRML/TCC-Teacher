namespace TeacherAPI.Application.Dtos;

public sealed class ProfessorResponse
{
    public string Id { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string Subject { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public bool IsActive { get; init; }
    public DateTime? CreatedAt { get; init; }
}