using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ContosoUniversity.DTOs;

public class DepartmentDto
{
    [JsonPropertyName("departmentID")]
    public int DepartmentID { get; set; }

    [StringLength(50, MinimumLength = 3)]
    [JsonPropertyName("name")]
    public string Name { get; set; }

    [DataType(DataType.Currency)]
    [JsonPropertyName("budget")]
    public decimal Budget { get; set; }

    [DataType(DataType.Date)]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
    [JsonPropertyName("startDate")]
    public DateTime StartDate { get; set; }

    [JsonPropertyName("instructorID")]
    public int? InstructorID { get; set; }

    [JsonPropertyName("administrator")]
    public InstructorDto Administrator { get; set; }

    [JsonPropertyName("courses")]
    public ICollection<CourseDto> Courses { get; set; } = new List<CourseDto>();
}
