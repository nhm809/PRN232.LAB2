using System.Xml.Serialization;
using PRN232.LMS.Services.Models.Responses;

namespace PRN232.LMS.Services.Common;

public sealed class CollectionResponse
{
    [XmlArrayItem("Semester", typeof(SemesterResponse))]
    [XmlArrayItem("Course", typeof(CourseResponse))]
    [XmlArrayItem("Subject", typeof(SubjectResponse))]
    [XmlArrayItem("Student", typeof(StudentResponse))]
    [XmlArrayItem("Enrollment", typeof(EnrollmentResponse))]
    [XmlArrayItem("SelectedFields", typeof(SelectedFieldsResponse))]
    public List<object> Items { get; set; } = [];

    public PaginationMetadata Pagination { get; set; } = new();
}
