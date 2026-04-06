using TeacherAPI.Application.Dtos;
using TeacherAPI.Application.Models;

namespace TeacherAPI.Application.Services;

public interface IProfessorService
{
    Task<ProfessorResponse> CreateAsync(CreateProfessorRequest request);
    Task<ProfessorResponse> GetByIdAsync(string id);
    Task<PagedResult<ProfessorResponse>> GetAllAsync(int pageNumber, int pageSize);
    Task<ProfessorResponse> UpdateAsync(string id, UpdateProfessorRequest request);
    Task DeleteAsync(string id);
    Task<IReadOnlyList<ProfessorResponse>> SearchAsync(SearchProfessorRequest request);
}