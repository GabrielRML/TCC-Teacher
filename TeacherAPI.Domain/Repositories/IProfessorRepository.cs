using TeacherAPI.Domain.Aggregates.ProfessorAggregate;

namespace TeacherAPI.Domain.Repositories;

public interface IProfessorRepository
{
    Task<Professor> AddAsync(Professor professor);
    Task<Professor?> GetByIdAsync(string id);
    Task<IReadOnlyList<Professor>> GetAllAsync(int pageNumber, int pageSize);
    Task<Professor> UpdateAsync(Professor professor);
    Task DeleteAsync(string id);
    Task<IReadOnlyList<Professor>> SearchAsync(ProfessorSearchCriteria criteria);
}