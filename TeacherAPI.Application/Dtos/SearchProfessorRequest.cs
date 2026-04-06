namespace TeacherAPI.Application.Dtos;

public sealed class SearchProfessorRequest
{
    public string? Subject { get; init; }
    public bool? IsActive { get; init; }
    public string? OrderBy { get; init; }
    public int? Limit { get; init; }
}