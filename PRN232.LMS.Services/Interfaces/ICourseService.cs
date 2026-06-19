using PRN232.LMS.Services.Models.Requests;
using PRN232.LMS.Services.Models.Responses;

namespace PRN232.LMS.Services.Interfaces;

public interface ICourseService : IResourceService<CourseRequest, CourseResponse>
{
}
