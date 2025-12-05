using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ContosoUniversity.DTOs;

public class CourseDto
{
    [JsonPropertyName("courseID")]
    public int CourseID { get; set; }

    [StringLength(50, MinimumLength = 3)]
    [JsonPropertyName("title")]
    public string Title { get; set; }

    [Range(0, 5)]
    [JsonPropertyName("credits")]
    public int Credits { get; set; }

    [JsonPropertyName("departmentID")]
    public int DepartmentID { get; set; }

    [JsonPropertyName("department")]
    public DepartmentDto Department { get; set; }

    [JsonPropertyName("enrollments")]
    public ICollection<EnrollmentDto> Enrollments { get; set; } = new List<EnrollmentDto>();

    [JsonPropertyName("instructors")]
    public ICollection<InstructorDto> Instructors { get; set; } = new List<InstructorDto>();
}
