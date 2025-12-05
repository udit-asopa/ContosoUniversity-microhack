using System.Text.Json.Serialization;

namespace ContosoUniversity.DTOs;

public class OfficeAssignmentDto
{
    [JsonPropertyName("instructorID")]
    public int InstructorID { get; set; }

    [JsonPropertyName("location")]
    public string Location { get; set; }
}
