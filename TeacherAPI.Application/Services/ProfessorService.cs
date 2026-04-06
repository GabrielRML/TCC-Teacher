using TeacherAPI.Application.Dtos;
using TeacherAPI.Application.Exceptions;
using TeacherAPI.Application.Models;
using TeacherAPI.Domain.Aggregates.ProfessorAggregate;
using TeacherAPI.Domain.Repositories;

namespace TeacherAPI.Application.Services;

public sealed class ProfessorService(IProfessorRepository repository) : IProfessorService
{
    public async Task<ProfessorResponse> CreateAsync(CreateProfessorRequest request)
    {
        var professor = Professor.Create(request.Name, request.Subject, request.Email);
        var saved = await repository.AddAsync(professor);
        return ToResponse(saved);
    }

    public async Task<ProfessorResponse> GetByIdAsync(string id)
    {
        var professor = await repository.GetByIdAsync(id);
        if (professor is null)
        {
            throw new NotFoundException("Professor not found.");
        }

        return ToResponse(professor);
    }

    public async Task<PagedResult<ProfessorResponse>> GetAllAsync(int pageNumber, int pageSize)
    {
        var professors = await repository.GetAllAsync(pageNumber, pageSize);
        return new PagedResult<ProfessorResponse>
        {
            PageNumber = pageNumber,
            PageSize = pageSize,
            Items = professors.Select(ToResponse).ToList()
        };
    }

    public async Task<ProfessorResponse> UpdateAsync(string id, UpdateProfessorRequest request)
    {
        var existing = await repository.GetByIdAsync(id);
        if (existing is null)
        {
            throw new NotFoundException("Professor not found.");
        }

        existing.Update(request.Name, request.Subject, request.Email, request.IsActive);
        var updated = await repository.UpdateAsync(existing);
        return ToResponse(updated);
    }

    public async Task DeleteAsync(string id)
    {
        var existing = await repository.GetByIdAsync(id);
        if (existing is null)
        {
            throw new NotFoundException("Professor not found.");
        }

        await repository.DeleteAsync(id);
    }

    public async Task<IReadOnlyList<ProfessorResponse>> SearchAsync(SearchProfessorRequest request)
    {
        var criteria = new ProfessorSearchCriteria
        {
            Subject = request.Subject,
            IsActive = request.IsActive,
            OrderBy = request.OrderBy,
            Limit = request.Limit
        };

        var professors = await repository.SearchAsync(criteria);
        return professors.Select(ToResponse).ToList();
    }

    private static ProfessorResponse ToResponse(Professor professor) =>
        new()
        {
            Id = professor.Id,
            Name = professor.Name,
            Subject = professor.Subject.Value,
            Email = professor.Email.Value,
            IsActive = professor.IsActive,
            CreatedAt = professor.CreatedAt
        };
}