using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PRN232.LMS.Services.Common;
using PRN232.LMS.Services.Interfaces;
using PRN232.LMS.Services.Models.Requests;
using PRN232.LMS.Services.Models.Responses;

namespace PRN232.LMS.API.Controllers;

[ApiVersion(1.0)]
[Route("api/v{version:apiVersion}/students")]
public sealed class StudentsController : ApiControllerBase
{
    private readonly IStudentService _studentService;

    public StudentsController(IStudentService studentService)
    {
        _studentService = studentService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<CollectionResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<CollectionResponse>>> Get(
        [FromQuery] ResourceQueryParameters parameters,
        [FromHeader(Name = "X-Request-Id")] string? requestId,
        CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(requestId))
        {
            Response.Headers["X-Request-Id"] = requestId;
        }

        var result = await _studentService.GetAsync(parameters, cancellationToken);
        return OkResponse(result);
    }

    [HttpGet("{id:int}", Name = "GetStudentById")]
    [ProducesResponseType(typeof(ApiResponse<StudentResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<StudentResponse>>> GetById([FromRoute] int id, CancellationToken cancellationToken)
    {
        var result = await _studentService.GetByIdAsync(id, cancellationToken);
        return result is null ? NotFoundResponse("Student", id) : OkResponse(result);
    }

    [HttpPost]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<StudentResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<StudentResponse>>> Create([FromBody] StudentRequest request, CancellationToken cancellationToken)
    {
        var result = await _studentService.CreateAsync(request, cancellationToken);
        return CreatedResponse(nameof(GetById), new { id = result.StudentId }, result);
    }

    [HttpPut("{id:int}")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<StudentResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<StudentResponse>>> Update(int id, [FromBody] StudentRequest request, CancellationToken cancellationToken)
    {
        var result = await _studentService.UpdateAsync(id, request, cancellationToken);
        return result is null ? NotFoundResponse("Student", id) : OkResponse(result);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<object>>> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await _studentService.DeleteAsync(id, cancellationToken);
        return deleted ? DeletedResponse() : NotFoundResponse("Student", id);
    }
}
