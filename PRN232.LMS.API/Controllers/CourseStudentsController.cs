using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using PRN232.LMS.Services.Common;
using PRN232.LMS.Services.Interfaces;
using PRN232.LMS.Services.Models.Requests;

namespace PRN232.LMS.API.Controllers;

[ApiVersionNeutral]
[Route("api/courses/{courseId:int}/students")]
public sealed class CourseStudentsController : ApiControllerBase
{
    private readonly IStudentService _studentService;

    public CourseStudentsController(IStudentService studentService)
    {
        _studentService = studentService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<CollectionResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<CollectionResponse>>> Get(
        [FromRoute] int courseId,
        [FromQuery] ResourceQueryParameters parameters,
        CancellationToken cancellationToken)
    {
        var result = await _studentService.GetByCourseIdAsync(courseId, parameters, cancellationToken);
        return result is null ? NotFoundResponse("Course", courseId) : OkResponse(result);
    }
}
