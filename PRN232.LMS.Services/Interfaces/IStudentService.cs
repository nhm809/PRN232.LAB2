using PRN232.LMS.Services.Common;
using PRN232.LMS.Services.Models.Requests;
using PRN232.LMS.Services.Models.Responses;

namespace PRN232.LMS.Services.Interfaces;

public interface IStudentService : IResourceService<StudentRequest, StudentResponse>
{
    Task<CollectionResponse?> GetByCourseIdAsync(int courseId, ResourceQueryParameters parameters, CancellationToken cancellationToken = default);
}
