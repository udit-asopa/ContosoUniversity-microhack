using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ContosoUniversity.DTOs;

public class InstructorDto
{
    [JsonPropertyName("id")]
    public int ID { get; set; }

    [Required]
    [StringLength(50)]
    [JsonPropertyName("lastName")]
    public string LastName { get; set; }

    [Required]
    [StringLength(50)]
    [JsonPropertyName("firstMidName")]
    public string FirstMidName { get; set; }

    [DataType(DataType.Date)]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
    [JsonPropertyName("hireDate")]
    public DateTime HireDate { get; set; }

    [JsonPropertyName("officeAssignment")]
    public OfficeAssignmentDto OfficeAssignment { get; set; }

    [JsonPropertyName("courses")]
    public ICollection<CourseDto> Courses { get; set; } = new List<CourseDto>();
}
