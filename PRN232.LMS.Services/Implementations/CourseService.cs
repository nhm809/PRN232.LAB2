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

public sealed class CourseService : ICourseService
{
    private readonly IRepository<Course> _courses;
    private readonly IRepository<Semester> _semesters;

    public CourseService(IRepository<Course> courses, IRepository<Semester> semesters)
    {
        _courses = courses;
        _semesters = semesters;
    }

    public async Task<CollectionResponse> GetAsync(ResourceQueryParameters parameters, CancellationToken cancellationToken = default)
    {
        var expand = QueryParameterHelper.ParseCsv(parameters.Expand);
        var query = ApplyIncludes(_courses.Query(), expand);

        if (!string.IsNullOrWhiteSpace(parameters.Search))
        {
            var search = parameters.Search.Trim();
            query = query.Where(x =>
                x.CourseName.Contains(search)
                || x.Semester!.SemesterName.Contains(search));
        }

        query = ApplySort(query, parameters.Sort);

        var paged = await QueryExecutor.ToPagedResultAsync(query, parameters, cancellationToken);
        var responses = paged.Items
            .Select(item => ResponseMapper.ToCourseResponse(item, expand))
            .ToList();

        return FieldSelector.ToCollectionResponse(responses, paged.Pagination, parameters);
    }

    public async Task<CourseResponse?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var expand = QueryParameterHelper.ParseCsv("semester,enrollments,students");
        var entity = await _courses.Query()
            .Include(x => x.Semester)
            .Include(x => x.Enrollments)
                .ThenInclude(x => x.Student)
            .FirstOrDefaultAsync(x => x.CourseId == id, cancellationToken);

        return entity is null ? null : ResponseMapper.ToCourseResponse(entity, expand);
    }

    public async Task<CourseResponse> CreateAsync(CourseRequest request, CancellationToken cancellationToken = default)
    {
        await EnsureSemesterExistsAsync(request.SemesterId, cancellationToken);

        var model = new CourseBusinessModel
        {
            CourseName = request.CourseName.Trim(),
            SemesterId = request.SemesterId
        };

        var entity = new Course
        {
            CourseName = model.CourseName,
            SemesterId = model.SemesterId
        };

        await _courses.AddAsync(entity, cancellationToken);
        await _courses.SaveChangesAsync(cancellationToken);

        return (await GetByIdAsync(entity.CourseId, cancellationToken))!;
    }

    public async Task<CourseResponse?> UpdateAsync(int id, CourseRequest request, CancellationToken cancellationToken = default)
    {
        await EnsureSemesterExistsAsync(request.SemesterId, cancellationToken);

        var entity = await _courses.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            return null;
        }

        var model = new CourseBusinessModel
        {
            CourseId = id,
            CourseName = request.CourseName.Trim(),
            SemesterId = request.SemesterId
        };

        entity.CourseName = model.CourseName;
        entity.SemesterId = model.SemesterId;

        _courses.Update(entity);
        await _courses.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(id, cancellationToken);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _courses.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            return false;
        }

        _courses.Remove(entity);
        await _courses.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static IQueryable<Course> ApplyIncludes(IQueryable<Course> query, IReadOnlySet<string> expand)
    {
        if (expand.Contains("semester"))
        {
            query = query.Include(x => x.Semester);
        }

        if (expand.Contains("enrollments") || expand.Contains("enrollment") || expand.Contains("students") || expand.Contains("student"))
        {
            query = query.Include(x => x.Enrollments)
                .ThenInclude(x => x.Student);
        }

        return query;
    }

    private static IQueryable<Course> ApplySort(IQueryable<Course> query, string? sort)
    {
        IOrderedQueryable<Course>? ordered = null;

        foreach (var descriptor in QueryParameterHelper.ParseSort(sort))
        {
            query = descriptor.Field.ToLowerInvariant() switch
            {
                "courseid" or "id" => SortHelper.Apply(query, ref ordered, x => x.CourseId, descriptor.Descending),
                "coursename" or "name" => SortHelper.Apply(query, ref ordered, x => x.CourseName, descriptor.Descending),
                "semesterid" => SortHelper.Apply(query, ref ordered, x => x.SemesterId, descriptor.Descending),
                "semestername" or "semester" => SortHelper.Apply(query, ref ordered, x => x.Semester!.SemesterName, descriptor.Descending),
                _ => query
            };
        }

        return ordered ?? query.OrderBy(x => x.CourseId);
    }

    private async Task EnsureSemesterExistsAsync(int semesterId, CancellationToken cancellationToken)
    {
        if (!await _semesters.ExistsAsync(x => x.SemesterId == semesterId, cancellationToken))
        {
            throw new ServiceValidationException($"Semester with id {semesterId} does not exist.");
        }
    }
}
