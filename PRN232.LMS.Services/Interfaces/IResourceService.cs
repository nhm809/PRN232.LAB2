using PRN232.LMS.Services.Common;
using PRN232.LMS.Services.Models.Requests;

namespace PRN232.LMS.Services.Interfaces;

public interface IResourceService<TRequest, TResponse>
{
    Task<CollectionResponse> GetAsync(ResourceQueryParameters parameters, CancellationToken cancellationToken = default);
    Task<TResponse?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<TResponse> CreateAsync(TRequest request, CancellationToken cancellationToken = default);
    Task<TResponse?> UpdateAsync(int id, TRequest request, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
