using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PRN232.LMS.Services.Common;
using PRN232.LMS.Services.Interfaces;
using PRN232.LMS.Services.Models.Requests;
using PRN232.LMS.Services.Models.Responses;

namespace PRN232.LMS.API.Controllers;

[ApiVersion(1.0)]
[Route("api/v{version:apiVersion}/subjects")]
public sealed class SubjectsController : ApiControllerBase
{
    private readonly ISubjectService _subjectService;

    public SubjectsController(ISubjectService subjectService)
    {
        _subjectService = subjectService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<CollectionResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<CollectionResponse>>> Get([FromQuery] ResourceQueryParameters parameters, CancellationToken cancellationToken)
    {
        var result = await _subjectService.GetAsync(parameters, cancellationToken);
        return OkResponse(result);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<SubjectResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<SubjectResponse>>> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await _subjectService.GetByIdAsync(id, cancellationToken);
        return result is null ? NotFoundResponse("Subject", id) : OkResponse(result);
    }

    [HttpPost]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<SubjectResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<SubjectResponse>>> Create([FromBody] SubjectRequest request, CancellationToken cancellationToken)
    {
        var result = await _subjectService.CreateAsync(request, cancellationToken);
        return CreatedResponse(nameof(GetById), new { id = result.SubjectId }, result);
    }

    [HttpPut("{id:int}")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<SubjectResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<SubjectResponse>>> Update(int id, [FromBody] SubjectRequest request, CancellationToken cancellationToken)
    {
        var result = await _subjectService.UpdateAsync(id, request, cancellationToken);
        return result is null ? NotFoundResponse("Subject", id) : OkResponse(result);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<object>>> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await _subjectService.DeleteAsync(id, cancellationToken);
        return deleted ? DeletedResponse() : NotFoundResponse("Subject", id);
    }
}
