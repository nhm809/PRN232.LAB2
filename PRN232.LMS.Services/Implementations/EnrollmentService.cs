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

public sealed class EnrollmentService : IEnrollmentService
{
    private readonly IRepository<Enrollment> _enrollments;
    private readonly IRepository<Student> _students;
    private readonly IRepository<Course> _courses;

    public EnrollmentService(
        IRepository<Enrollment> enrollments,
        IRepository<Student> students,
        IRepository<Course> courses)
    {
        _enrollments = enrollments;
        _students = students;
        _courses = courses;
    }

    public async Task<CollectionResponse> GetAsync(ResourceQueryParameters parameters, CancellationToken cancellationToken = default)
    {
        var expand = QueryParameterHelper.ParseCsv(parameters.Expand);
        var query = ApplyIncludes(_enrollments.Query(), expand);

        return await BuildCollectionResponseAsync(query, parameters, expand, cancellationToken);
    }

    public async Task<CollectionResponse?> GetByCourseIdAsync(int courseId, ResourceQueryParameters parameters, CancellationToken cancellationToken = default)
    {
        if (!await _courses.ExistsAsync(x => x.CourseId == courseId, cancellationToken))
        {
            return null;
        }

        var expand = QueryParameterHelper.ParseCsv(parameters.Expand);
        var query = ApplyIncludes(_enrollments.Query().Where(x => x.CourseId == courseId), expand);

        return await BuildCollectionResponseAsync(query, parameters, expand, cancellationToken);
    }

    public async Task<EnrollmentResponse?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var expand = QueryParameterHelper.ParseCsv("student,course");
        var entity = await _enrollments.Query()
            .Include(x => x.Student)
            .Include(x => x.Course)
                .ThenInclude(x => x!.Semester)
            .FirstOrDefaultAsync(x => x.EnrollmentId == id, cancellationToken);

        return entity is null ? null : ResponseMapper.ToEnrollmentResponse(entity, expand);
    }

    public async Task<EnrollmentResponse> CreateAsync(EnrollmentRequest request, CancellationToken cancellationToken = default)
    {
        await EnsureStudentAndCourseExistAsync(request.StudentId, request.CourseId, cancellationToken);

        var model = new EnrollmentBusinessModel
        {
            StudentId = request.StudentId,
            CourseId = request.CourseId,
            EnrollDate = request.EnrollDate ?? DateTime.UtcNow,
            Status = request.Status.Trim()
        };

        var entity = new Enrollment
        {
            StudentId = model.StudentId,
            CourseId = model.CourseId,
            EnrollDate = model.EnrollDate,
            Status = model.Status
        };

        await _enrollments.AddAsync(entity, cancellationToken);
        await _enrollments.SaveChangesAsync(cancellationToken);

        return (await GetByIdAsync(entity.EnrollmentId, cancellationToken))!;
    }

    public async Task<EnrollmentResponse?> UpdateAsync(int id, EnrollmentRequest request, CancellationToken cancellationToken = default)
    {
        await EnsureStudentAndCourseExistAsync(request.StudentId, request.CourseId, cancellationToken);

        var entity = await _enrollments.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            return null;
        }

        var model = new EnrollmentBusinessModel
        {
            EnrollmentId = id,
            StudentId = request.StudentId,
            CourseId = request.CourseId,
            EnrollDate = request.EnrollDate ?? entity.EnrollDate,
            Status = request.Status.Trim()
        };

        entity.StudentId = model.StudentId;
        entity.CourseId = model.CourseId;
        entity.EnrollDate = model.EnrollDate;
        entity.Status = model.Status;

        _enrollments.Update(entity);
        await _enrollments.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(id, cancellationToken);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _enrollments.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            return false;
        }

        _enrollments.Remove(entity);
        await _enrollments.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static async Task<CollectionResponse> BuildCollectionResponseAsync(
        IQueryable<Enrollment> query,
        ResourceQueryParameters parameters,
        IReadOnlySet<string> expand,
        CancellationToken cancellationToken)
    {

        if (!string.IsNullOrWhiteSpace(parameters.Search))
        {
            var search = parameters.Search.Trim();
            query = query.Where(x =>
                x.Status.Contains(search)
                || x.Student!.FullName.Contains(search)
                || x.Student.Email.Contains(search)
                || x.Course!.CourseName.Contains(search));
        }

        query = ApplySort(query, parameters.Sort);

        var paged = await QueryExecutor.ToPagedResultAsync(query, parameters, cancellationToken);
        var responses = paged.Items
            .Select(item => ResponseMapper.ToEnrollmentResponse(item, expand))
            .ToList();

        return FieldSelector.ToCollectionResponse(responses, paged.Pagination, parameters);
    }

    private static IQueryable<Enrollment> ApplyIncludes(IQueryable<Enrollment> query, IReadOnlySet<string> expand)
    {
        if (expand.Contains("student") || expand.Contains("students"))
        {
            query = query.Include(x => x.Student);
        }

        if (expand.Contains("course") || expand.Contains("courses"))
        {
            query = query.Include(x => x.Course)
                .ThenInclude(x => x!.Semester);
        }

        return query;
    }

    private static IQueryable<Enrollment> ApplySort(IQueryable<Enrollment> query, string? sort)
    {
        IOrderedQueryable<Enrollment>? ordered = null;

        foreach (var descriptor in QueryParameterHelper.ParseSort(sort))
        {
            query = descriptor.Field.ToLowerInvariant() switch
            {
                "enrollmentid" or "id" => SortHelper.Apply(query, ref ordered, x => x.EnrollmentId, descriptor.Descending),
                "studentid" => SortHelper.Apply(query, ref ordered, x => x.StudentId, descriptor.Descending),
                "courseid" => SortHelper.Apply(query, ref ordered, x => x.CourseId, descriptor.Descending),
                "enrolldate" or "enrollmentdate" => SortHelper.Apply(query, ref ordered, x => x.EnrollDate, descriptor.Descending),
                "status" => SortHelper.Apply(query, ref ordered, x => x.Status, descriptor.Descending),
                "studentname" or "fullname" => SortHelper.Apply(query, ref ordered, x => x.Student!.FullName, descriptor.Descending),
                "coursename" => SortHelper.Apply(query, ref ordered, x => x.Course!.CourseName, descriptor.Descending),
                _ => query
            };
        }

        return ordered ?? query.OrderBy(x => x.EnrollmentId);
    }

    private async Task EnsureStudentAndCourseExistAsync(int studentId, int courseId, CancellationToken cancellationToken)
    {
        var studentExists = await _students.ExistsAsync(x => x.StudentId == studentId, cancellationToken);
        var courseExists = await _courses.ExistsAsync(x => x.CourseId == courseId, cancellationToken);
        var errors = new List<string>();

        if (!studentExists)
        {
            errors.Add($"Student with id {studentId} does not exist.");
        }

        if (!courseExists)
        {
            errors.Add($"Course with id {courseId} does not exist.");
        }

        if (errors.Count > 0)
        {
            throw new ServiceValidationException(errors.ToArray());
        }
    }
}
