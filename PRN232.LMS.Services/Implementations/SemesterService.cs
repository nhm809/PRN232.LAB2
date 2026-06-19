using Microsoft.EntityFrameworkCore;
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

public sealed class SemesterService : ISemesterService
{
    private readonly IRepository<Semester> _semesters;

    public SemesterService(IRepository<Semester> semesters)
    {
        _semesters = semesters;
    }

    public async Task<CollectionResponse> GetAsync(ResourceQueryParameters parameters, CancellationToken cancellationToken = default)
    {
        var expand = QueryParameterHelper.ParseCsv(parameters.Expand);
        var query = _semesters.Query();

        if (expand.Contains("courses") || expand.Contains("course"))
        {
            query = query.Include(x => x.Courses);
        }

        if (!string.IsNullOrWhiteSpace(parameters.Search))
        {
            var search = parameters.Search.Trim();
            query = query.Where(x => x.SemesterName.Contains(search));
        }

        query = ApplySort(query, parameters.Sort);

        var paged = await QueryExecutor.ToPagedResultAsync(query, parameters, cancellationToken);
        var responses = paged.Items
            .Select(item => ResponseMapper.ToSemesterResponse(item, expand))
            .ToList();

        return FieldSelector.ToCollectionResponse(responses, paged.Pagination, parameters);
    }

    public async Task<SemesterResponse?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var expand = QueryParameterHelper.ParseCsv("courses");
        var entity = await _semesters.Query()
            .Include(x => x.Courses)
            .FirstOrDefaultAsync(x => x.SemesterId == id, cancellationToken);

        return entity is null ? null : ResponseMapper.ToSemesterResponse(entity, expand);
    }

    public async Task<SemesterResponse> CreateAsync(SemesterRequest request, CancellationToken cancellationToken = default)
    {
        EnsureValidDateRange(request.StartDate, request.EndDate);

        var model = new SemesterBusinessModel
        {
            SemesterName = request.SemesterName.Trim(),
            StartDate = request.StartDate,
            EndDate = request.EndDate
        };

        var entity = new Semester
        {
            SemesterName = model.SemesterName,
            StartDate = model.StartDate,
            EndDate = model.EndDate
        };

        await _semesters.AddAsync(entity, cancellationToken);
        await _semesters.SaveChangesAsync(cancellationToken);

        return (await GetByIdAsync(entity.SemesterId, cancellationToken))!;
    }

    public async Task<SemesterResponse?> UpdateAsync(int id, SemesterRequest request, CancellationToken cancellationToken = default)
    {
        EnsureValidDateRange(request.StartDate, request.EndDate);

        var entity = await _semesters.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            return null;
        }

        var model = new SemesterBusinessModel
        {
            SemesterId = id,
            SemesterName = request.SemesterName.Trim(),
            StartDate = request.StartDate,
            EndDate = request.EndDate
        };

        entity.SemesterName = model.SemesterName;
        entity.StartDate = model.StartDate;
        entity.EndDate = model.EndDate;

        _semesters.Update(entity);
        await _semesters.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(id, cancellationToken);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _semesters.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            return false;
        }

        _semesters.Remove(entity);
        await _semesters.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static IQueryable<Semester> ApplySort(IQueryable<Semester> query, string? sort)
    {
        IOrderedQueryable<Semester>? ordered = null;

        foreach (var descriptor in QueryParameterHelper.ParseSort(sort))
        {
            query = descriptor.Field.ToLowerInvariant() switch
            {
                "semesterid" or "id" => SortHelper.Apply(query, ref ordered, x => x.SemesterId, descriptor.Descending),
                "semestername" or "name" => SortHelper.Apply(query, ref ordered, x => x.SemesterName, descriptor.Descending),
                "startdate" => SortHelper.Apply(query, ref ordered, x => x.StartDate, descriptor.Descending),
                "enddate" => SortHelper.Apply(query, ref ordered, x => x.EndDate, descriptor.Descending),
                _ => query
            };
        }

        return ordered ?? query.OrderBy(x => x.SemesterId);
    }

    private static void EnsureValidDateRange(DateTime startDate, DateTime endDate)
    {
        if (endDate < startDate)
        {
            throw new ServiceValidationException("EndDate must be greater than or equal to StartDate.");
        }
    }
}
