using PRN232.LMS.Repositories.Entities;
using PRN232.LMS.Repositories.Repositories;
using PRN232.LMS.Services.Common;
using PRN232.LMS.Services.Interfaces;
using PRN232.LMS.Services.Mappers;
using PRN232.LMS.Services.Models.Business;
using PRN232.LMS.Services.Models.Requests;
using PRN232.LMS.Services.Models.Responses;
using PRN232.LMS.Services.Utilities;

namespace PRN232.LMS.Services.Implementations;

public sealed class SubjectService : ISubjectService
{
    private readonly IRepository<Subject> _subjects;

    public SubjectService(IRepository<Subject> subjects)
    {
        _subjects = subjects;
    }

    public async Task<CollectionResponse> GetAsync(ResourceQueryParameters parameters, CancellationToken cancellationToken = default)
    {
        var query = _subjects.Query();

        if (!string.IsNullOrWhiteSpace(parameters.Search))
        {
            var search = parameters.Search.Trim();
            query = int.TryParse(search, out var credit)
                ? query.Where(x => x.SubjectCode.Contains(search) || x.SubjectName.Contains(search) || x.Credit == credit)
                : query.Where(x => x.SubjectCode.Contains(search) || x.SubjectName.Contains(search));
        }

        query = ApplySort(query, parameters.Sort);

        var paged = await QueryExecutor.ToPagedResultAsync(query, parameters, cancellationToken);
        var responses = paged.Items
            .Select(ResponseMapper.ToSubjectResponse)
            .ToList();

        return FieldSelector.ToCollectionResponse(responses, paged.Pagination, parameters);
    }

    public async Task<SubjectResponse?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _subjects.GetByIdAsync(id, cancellationToken);
        return entity is null ? null : ResponseMapper.ToSubjectResponse(entity);
    }

    public async Task<SubjectResponse> CreateAsync(SubjectRequest request, CancellationToken cancellationToken = default)
    {
        var model = new SubjectBusinessModel
        {
            SubjectCode = request.SubjectCode.Trim().ToUpperInvariant(),
            SubjectName = request.SubjectName.Trim(),
            Credit = request.Credit
        };

        var entity = new Subject
        {
            SubjectCode = model.SubjectCode,
            SubjectName = model.SubjectName,
            Credit = model.Credit
        };

        await _subjects.AddAsync(entity, cancellationToken);
        await _subjects.SaveChangesAsync(cancellationToken);

        return ResponseMapper.ToSubjectResponse(entity);
    }

    public async Task<SubjectResponse?> UpdateAsync(int id, SubjectRequest request, CancellationToken cancellationToken = default)
    {
        var entity = await _subjects.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            return null;
        }

        var model = new SubjectBusinessModel
        {
            SubjectId = id,
            SubjectCode = request.SubjectCode.Trim().ToUpperInvariant(),
            SubjectName = request.SubjectName.Trim(),
            Credit = request.Credit
        };

        entity.SubjectCode = model.SubjectCode;
        entity.SubjectName = model.SubjectName;
        entity.Credit = model.Credit;

        _subjects.Update(entity);
        await _subjects.SaveChangesAsync(cancellationToken);

        return ResponseMapper.ToSubjectResponse(entity);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _subjects.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            return false;
        }

        _subjects.Remove(entity);
        await _subjects.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static IQueryable<Subject> ApplySort(IQueryable<Subject> query, string? sort)
    {
        IOrderedQueryable<Subject>? ordered = null;

        foreach (var descriptor in QueryParameterHelper.ParseSort(sort))
        {
            query = descriptor.Field.ToLowerInvariant() switch
            {
                "subjectid" or "id" => SortHelper.Apply(query, ref ordered, x => x.SubjectId, descriptor.Descending),
                "subjectcode" or "code" => SortHelper.Apply(query, ref ordered, x => x.SubjectCode, descriptor.Descending),
                "subjectname" or "name" => SortHelper.Apply(query, ref ordered, x => x.SubjectName, descriptor.Descending),
                "credit" or "credits" => SortHelper.Apply(query, ref ordered, x => x.Credit, descriptor.Descending),
                _ => query
            };
        }

        return ordered ?? query.OrderBy(x => x.SubjectId);
    }
}
