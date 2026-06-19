using Microsoft.AspNetCore.Mvc;
using PRN232.LMS.Services.Common;

namespace PRN232.LMS.API.Controllers;

[ApiController]
[Produces("application/json", "application/xml")]
public abstract class ApiControllerBase : ControllerBase
{
    protected ActionResult<ApiResponse<T>> OkResponse<T>(T data)
    {
        return Ok(ApiResponse<T>.Ok(data));
    }

    protected ActionResult<ApiResponse<T>> CreatedResponse<T>(string actionName, object routeValues, T data)
    {
        return CreatedAtAction(actionName, routeValues, ApiResponse<T>.Ok(data, "Resource created successfully"));
    }

    protected ActionResult NotFoundResponse(string resourceName, int id)
    {
        return NotFound(ApiResponse<object>.Fail($"{resourceName} with id {id} was not found."));
    }

    protected ActionResult<ApiResponse<object>> DeletedResponse()
    {
        return Ok(ApiResponse<object>.Ok(null, "Resource deleted successfully"));
    }
}
