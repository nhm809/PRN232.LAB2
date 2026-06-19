using FluentValidation;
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

public sealed class StudentService : IStudentService
{
    private readonly IRepository<Student> _students;
    private readonly IRepository<Course> _courses;
    private readonly IValidator<StudentRequest> _validator;

    public StudentService(
        IRepository<Student> students,
        IRepository<Course> courses,
        IValidator<StudentRequest> validator)
    {
        _students = students;
        _courses = courses;
        _validator = validator;
    }

    public async Task<CollectionResponse> GetAsync(ResourceQueryParameters parameters, CancellationToken cancellationToken = default)
    {
        var expand = QueryParameterHelper.ParseCsv(parameters.Expand);
        var query = ApplyIncludes(_students.Query(), expand);

        if (!string.IsNullOrWhiteSpace(parameters.Search))
        {
            var search = parameters.Search.Trim();
            query = query.Where(x =>
                x.StudentCode.Contains(search)
                || x.FullName.Contains(search)
                || x.Email.Contains(search)
                || x.Phone.Contains(search));
        }

        query = ApplySort(query, parameters.Sort);

        var paged = await QueryExecutor.ToPagedResultAsync(query, parameters, cancellationToken);
        var responses = paged.Items
            .Select(item => ResponseMapper.ToStudentResponse(item, expand))
            .ToList();

        return FieldSelector.ToCollectionResponse(responses, paged.Pagination, parameters);
    }

    public async Task<CollectionResponse?> GetByCourseIdAsync(
        int courseId,
        ResourceQueryParameters parameters,
        CancellationToken cancellationToken = default)
    {
        if (!await _courses.ExistsAsync(x => x.CourseId == courseId, cancellationToken))
        {
            return null;
        }

        var expand = QueryParameterHelper.ParseCsv(parameters.Expand);
        var query = ApplyIncludes(
            _students.Query().Where(x => x.Enrollments.Any(enrollment => enrollment.CourseId == courseId)),
            expand);

        if (!string.IsNullOrWhiteSpace(parameters.Search))
        {
            var search = parameters.Search.Trim();
            query = query.Where(x =>
                x.StudentCode.Contains(search)
                || x.FullName.Contains(search)
                || x.Email.Contains(search)
                || x.Phone.Contains(search));
        }

        query = ApplySort(query, parameters.Sort);
        var paged = await QueryExecutor.ToPagedResultAsync(query, parameters, cancellationToken);
        var responses = paged.Items
            .Select(item => ResponseMapper.ToStudentResponse(item, expand))
            .ToList();

        return FieldSelector.ToCollectionResponse(responses, paged.Pagination, parameters);
    }

    public async Task<StudentResponse?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var expand = QueryParameterHelper.ParseCsv("enrollments,courses");
        var entity = await _students.Query()
            .Include(x => x.Enrollments)
                .ThenInclude(x => x.Course)
                    .ThenInclude(x => x!.Semester)
            .FirstOrDefaultAsync(x => x.StudentId == id, cancellationToken);

        return entity is null ? null : ResponseMapper.ToStudentResponse(entity, expand);
    }

    public async Task<StudentResponse> CreateAsync(StudentRequest request, CancellationToken cancellationToken = default)
    {
        await ValidateAsync(request, cancellationToken);
        await EnsureIdentityIsUniqueAsync(request.StudentCode, request.Email, null, cancellationToken);

        var model = new StudentBusinessModel
        {
            StudentCode = request.StudentCode.Trim().ToUpperInvariant(),
            FullName = request.FullName.Trim(),
            Email = request.Email.Trim().ToLowerInvariant(),
            Phone = request.Phone.Trim(),
            DateOfBirth = request.DateOfBirth
        };

        var entity = new Student
        {
            StudentCode = model.StudentCode,
            FullName = model.FullName,
            Email = model.Email,
            Phone = model.Phone,
            DateOfBirth = model.DateOfBirth
        };

        await _students.AddAsync(entity, cancellationToken);
        await _students.SaveChangesAsync(cancellationToken);

        return (await GetByIdAsync(entity.StudentId, cancellationToken))!;
    }

    public async Task<StudentResponse?> UpdateAsync(int id, StudentRequest request, CancellationToken cancellationToken = default)
    {
        await ValidateAsync(request, cancellationToken);
        await EnsureIdentityIsUniqueAsync(request.StudentCode, request.Email, id, cancellationToken);

        var entity = await _students.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            return null;
        }

        var model = new StudentBusinessModel
        {
            StudentId = id,
            StudentCode = request.StudentCode.Trim().ToUpperInvariant(),
            FullName = request.FullName.Trim(),
            Email = request.Email.Trim().ToLowerInvariant(),
            Phone = request.Phone.Trim(),
            DateOfBirth = request.DateOfBirth
        };

        entity.StudentCode = model.StudentCode;
        entity.FullName = model.FullName;
        entity.Email = model.Email;
        entity.Phone = model.Phone;
        entity.DateOfBirth = model.DateOfBirth;

        _students.Update(entity);
        await _students.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(id, cancellationToken);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _students.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            return false;
        }

        _students.Remove(entity);
        await _students.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static IQueryable<Student> ApplyIncludes(IQueryable<Student> query, IReadOnlySet<string> expand)
    {
        if (expand.Contains("enrollments") || expand.Contains("enrollment") || expand.Contains("courses") || expand.Contains("course"))
        {
            query = query.Include(x => x.Enrollments)
                .ThenInclude(x => x.Course)
                    .ThenInclude(x => x!.Semester);
        }

        return query;
    }

    private static IQueryable<Student> ApplySort(IQueryable<Student> query, string? sort)
    {
        IOrderedQueryable<Student>? ordered = null;

        foreach (var descriptor in QueryParameterHelper.ParseSort(sort))
        {
            query = descriptor.Field.ToLowerInvariant() switch
            {
                "studentid" or "id" => SortHelper.Apply(query, ref ordered, x => x.StudentId, descriptor.Descending),
                "studentcode" or "code" => SortHelper.Apply(query, ref ordered, x => x.StudentCode, descriptor.Descending),
                "fullname" or "name" => SortHelper.Apply(query, ref ordered, x => x.FullName, descriptor.Descending),
                "email" => SortHelper.Apply(query, ref ordered, x => x.Email, descriptor.Descending),
                "phone" => SortHelper.Apply(query, ref ordered, x => x.Phone, descriptor.Descending),
                "dateofbirth" or "dob" => SortHelper.Apply(query, ref ordered, x => x.DateOfBirth, descriptor.Descending),
                _ => query
            };
        }

        return ordered ?? query.OrderBy(x => x.StudentId);
    }

    private async Task EnsureIdentityIsUniqueAsync(
        string studentCode,
        string email,
        int? currentStudentId,
        CancellationToken cancellationToken)
    {
        var normalizedCode = studentCode.Trim().ToUpperInvariant();
        var normalizedEmail = email.Trim().ToLowerInvariant();
        var codeExists = await _students.ExistsAsync(
            x => x.StudentCode == normalizedCode && (!currentStudentId.HasValue || x.StudentId != currentStudentId.Value),
            cancellationToken);
        var emailExists = await _students.ExistsAsync(
            x => x.Email == normalizedEmail && (!currentStudentId.HasValue || x.StudentId != currentStudentId.Value),
            cancellationToken);
        var errors = new List<string>();

        if (codeExists)
        {
            errors.Add($"StudentCode '{normalizedCode}' is already used by another student.");
        }

        if (emailExists)
        {
            errors.Add($"Email '{normalizedEmail}' is already used by another student.");
        }

        if (errors.Count > 0)
        {
            throw new ServiceValidationException(errors.ToArray());
        }
    }

    private async Task ValidateAsync(StudentRequest request, CancellationToken cancellationToken)
    {
        var result = await _validator.ValidateAsync(request, cancellationToken);
        if (!result.IsValid)
        {
            throw new ServiceValidationException(result.Errors.Select(error => error.ErrorMessage).ToArray());
        }
    }
}
