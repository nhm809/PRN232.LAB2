using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PRN232.LMS.Services.Common;
using PRN232.LMS.Services.Interfaces;
using PRN232.LMS.Services.Models.Requests;
using PRN232.LMS.Services.Models.Responses;

namespace PRN232.LMS.API.Controllers;

[ApiVersion(1.0)]
[Route("api/v{version:apiVersion}/courses")]
public sealed class CoursesController : ApiControllerBase
{
    private readonly ICourseService _courseService;
    private readonly IEnrollmentService _enrollmentService;
    private readonly IStudentService _studentService;

    public CoursesController(
        ICourseService courseService,
        IEnrollmentService enrollmentService,
        IStudentService studentService)
    {
        _courseService = courseService;
        _enrollmentService = enrollmentService;
        _studentService = studentService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<CollectionResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<CollectionResponse>>> Get([FromQuery] ResourceQueryParameters parameters, CancellationToken cancellationToken)
    {
        var result = await _courseService.GetAsync(parameters, cancellationToken);
        return OkResponse(result);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<CourseResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<CourseResponse>>> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await _courseService.GetByIdAsync(id, cancellationToken);
        return result is null ? NotFoundResponse("Course", id) : OkResponse(result);
    }

    [HttpGet("{id:int}/enrollments")]
    [ProducesResponseType(typeof(ApiResponse<CollectionResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<CollectionResponse>>> GetEnrollments(
        int id,
        [FromQuery] ResourceQueryParameters parameters,
        CancellationToken cancellationToken)
    {
        var result = await _enrollmentService.GetByCourseIdAsync(id, parameters, cancellationToken);
        return result is null ? NotFoundResponse("Course", id) : OkResponse(result);
    }

    [HttpGet("{courseId:int}/students")]
    [ProducesResponseType(typeof(ApiResponse<CollectionResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<CollectionResponse>>> GetStudents(
        [FromRoute] int courseId,
        [FromQuery] ResourceQueryParameters parameters,
        CancellationToken cancellationToken)
    {
        var result = await _studentService.GetByCourseIdAsync(courseId, parameters, cancellationToken);
        return result is null ? NotFoundResponse("Course", courseId) : OkResponse(result);
    }

    [HttpPost]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<CourseResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<CourseResponse>>> Create([FromBody] CourseRequest request, CancellationToken cancellationToken)
    {
        var result = await _courseService.CreateAsync(request, cancellationToken);
        return CreatedResponse(nameof(GetById), new { id = result.CourseId }, result);
    }

    [HttpPut("{id:int}")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<CourseResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<CourseResponse>>> Update(int id, [FromBody] CourseRequest request, CancellationToken cancellationToken)
    {
        var result = await _courseService.UpdateAsync(id, request, cancellationToken);
        return result is null ? NotFoundResponse("Course", id) : OkResponse(result);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<object>>> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await _courseService.DeleteAsync(id, cancellationToken);
        return deleted ? DeletedResponse() : NotFoundResponse("Course", id);
    }
}
