using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PRN232.LMS.Services.Common;
using PRN232.LMS.Services.Interfaces;
using PRN232.LMS.Services.Models.Requests;
using PRN232.LMS.Services.Models.Responses;

namespace PRN232.LMS.API.Controllers;

[ApiVersion(1.0)]
[Route("api/v{version:apiVersion}/enrollments")]
public sealed class EnrollmentsController : ApiControllerBase
{
    private readonly IEnrollmentService _enrollmentService;

    public EnrollmentsController(IEnrollmentService enrollmentService)
    {
        _enrollmentService = enrollmentService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<CollectionResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<CollectionResponse>>> Get([FromQuery] ResourceQueryParameters parameters, CancellationToken cancellationToken)
    {
        var result = await _enrollmentService.GetAsync(parameters, cancellationToken);
        return OkResponse(result);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<EnrollmentResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<EnrollmentResponse>>> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await _enrollmentService.GetByIdAsync(id, cancellationToken);
        return result is null ? NotFoundResponse("Enrollment", id) : OkResponse(result);
    }

    [HttpPost]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<EnrollmentResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<EnrollmentResponse>>> Create([FromBody] EnrollmentRequest request, CancellationToken cancellationToken)
    {
        var result = await _enrollmentService.CreateAsync(request, cancellationToken);
        return CreatedResponse(nameof(GetById), new { id = result.EnrollmentId }, result);
    }

    [HttpPut("{id:int}")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<EnrollmentResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<EnrollmentResponse>>> Update(int id, [FromBody] EnrollmentRequest request, CancellationToken cancellationToken)
    {
        var result = await _enrollmentService.UpdateAsync(id, request, cancellationToken);
        return result is null ? NotFoundResponse("Enrollment", id) : OkResponse(result);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<object>>> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await _enrollmentService.DeleteAsync(id, cancellationToken);
        return deleted ? DeletedResponse() : NotFoundResponse("Enrollment", id);
    }
}
