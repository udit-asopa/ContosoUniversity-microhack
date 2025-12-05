using System.Text.Json.Serialization;

namespace ContosoUniversity.DTOs;

public class EnrollmentDto
{
    [JsonPropertyName("enrollmentID")]
    public int EnrollmentID { get; set; }

    [JsonPropertyName("courseID")]
    public int CourseID { get; set; }

    [JsonPropertyName("studentID")]
    public int StudentID { get; set; }

    [JsonPropertyName("grade")]
    public string Grade { get; set; }

    [JsonPropertyName("course")]
    public CourseDto Course { get; set; }

    [JsonPropertyName("student")]
    public StudentDto Student { get; set; }
}
