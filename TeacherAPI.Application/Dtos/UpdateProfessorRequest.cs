namespace TeacherAPI.Application.Dtos;

public sealed class UpdateProfessorRequest
{
    public string Name { get; init; } = string.Empty;
    public string Subject { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public bool IsActive { get; init; }
}