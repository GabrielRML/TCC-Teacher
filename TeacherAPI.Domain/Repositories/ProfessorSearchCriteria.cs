namespace TeacherAPI.Domain.Repositories;

public sealed class ProfessorSearchCriteria
{
    public string? Subject { get; init; }
    public bool? IsActive { get; init; }
    public string? OrderBy { get; init; }
    public int? Limit { get; init; }
}