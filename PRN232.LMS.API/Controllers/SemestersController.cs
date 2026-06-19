using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PRN232.LMS.Services.Common;
using PRN232.LMS.Services.Interfaces;
using PRN232.LMS.Services.Models.Requests;
using PRN232.LMS.Services.Models.Responses;

namespace PRN232.LMS.API.Controllers;

[ApiVersion(1.0)]
[Route("api/v{version:apiVersion}/semesters")]
public sealed class SemestersController : ApiControllerBase
{
    private readonly ISemesterService _semesterService;

    public SemestersController(ISemesterService semesterService)
    {
        _semesterService = semesterService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<CollectionResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<CollectionResponse>>> Get([FromQuery] ResourceQueryParameters parameters, CancellationToken cancellationToken)
    {
        var result = await _semesterService.GetAsync(parameters, cancellationToken);
        return OkResponse(result);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<SemesterResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<SemesterResponse>>> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await _semesterService.GetByIdAsync(id, cancellationToken);
        return result is null ? NotFoundResponse("Semester", id) : OkResponse(result);
    }

    [HttpPost]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<SemesterResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<SemesterResponse>>> Create([FromBody] SemesterRequest request, CancellationToken cancellationToken)
    {
        var result = await _semesterService.CreateAsync(request, cancellationToken);
        return CreatedResponse(nameof(GetById), new { id = result.SemesterId }, result);
    }

    [HttpPut("{id:int}")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<SemesterResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<SemesterResponse>>> Update(int id, [FromBody] SemesterRequest request, CancellationToken cancellationToken)
    {
        var result = await _semesterService.UpdateAsync(id, request, cancellationToken);
        return result is null ? NotFoundResponse("Semester", id) : OkResponse(result);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<object>>> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await _semesterService.DeleteAsync(id, cancellationToken);
        return deleted ? DeletedResponse() : NotFoundResponse("Semester", id);
    }
}
