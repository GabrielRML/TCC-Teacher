using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using TeacherAPI.Application.Dtos;
using TeacherAPI.Application.Models;
using TeacherAPI.Application.Services;

namespace TeacherAPI.API.Controllers;

[ApiController]
[Route("api/teachers")]
public sealed class ProfessorController(IProfessorService professorService, IValidator<SearchProfessorRequest> searchValidator) : ControllerBase
{
    [HttpGet("search")]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ProfessorResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Search([FromQuery] SearchProfessorRequest request)
    {
        await searchValidator.ValidateAndThrowAsync(request);
        var data = await professorService.SearchAsync(request);
        return Ok(ApiResponse<IReadOnlyList<ProfessorResponse>>.Ok("Professors found.", data));
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<ProfessorResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
    {
        if (pageNumber < 1 || pageSize < 1)
        {
            return BadRequest(ApiResponse<object>.Fail("pageNumber and pageSize must be greater than zero."));
        }

        var data = await professorService.GetAllAsync(pageNumber, pageSize);
        return Ok(ApiResponse<PagedResult<ProfessorResponse>>.Ok("Professors listed successfully.", data));
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ApiResponse<ProfessorResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(string id)
    {
        var data = await professorService.GetByIdAsync(id);
        return Ok(ApiResponse<ProfessorResponse>.Ok("Professor found.", data));
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<ProfessorResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateProfessorRequest request)
    {
        var created = await professorService.CreateAsync(request);
        var response = ApiResponse<ProfessorResponse>.Ok("Professor created successfully.", created);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, response);
    }

    [HttpPut("{id}")]
    [ProducesResponseType(typeof(ApiResponse<ProfessorResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(string id, [FromBody] UpdateProfessorRequest request)
    {
        var updated = await professorService.UpdateAsync(id, request);
        return Ok(ApiResponse<ProfessorResponse>.Ok("Professor updated successfully.", updated));
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(string id)
    {
        await professorService.DeleteAsync(id);
        return Ok(ApiResponse<object>.Ok("Professor deleted successfully.", null));
    }
}