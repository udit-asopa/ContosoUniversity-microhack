using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ContosoUniversity.DTOs;

public class StudentDto
{
    [JsonPropertyName("id")]
    public int ID { get; set; }

    [Required]
    [StringLength(50)]
    [JsonPropertyName("lastName")]
    public string LastName { get; set; }

    [Required]
    [StringLength(50, ErrorMessage = "First name cannot be longer than 50 characters.")]
    [JsonPropertyName("firstMidName")]
    public string FirstMidName { get; set; }

    [DataType(DataType.Date)]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
    [JsonPropertyName("enrollmentDate")]
    public DateTime EnrollmentDate { get; set; }

    [JsonPropertyName("enrollments")]
    public ICollection<EnrollmentDto> Enrollments { get; set; } = new List<EnrollmentDto>();
}
