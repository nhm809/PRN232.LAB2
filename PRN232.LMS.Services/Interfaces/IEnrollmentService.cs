using PRN232.LMS.Services.Models.Requests;
using PRN232.LMS.Services.Models.Responses;
using PRN232.LMS.Services.Common;

namespace PRN232.LMS.Services.Interfaces;

public interface IEnrollmentService : IResourceService<EnrollmentRequest, EnrollmentResponse>
{
    Task<CollectionResponse?> GetByCourseIdAsync(int courseId, ResourceQueryParameters parameters, CancellationToken cancellationToken = default);
}
