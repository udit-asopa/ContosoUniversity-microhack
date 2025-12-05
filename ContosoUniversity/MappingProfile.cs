using AutoMapper;
using ContosoUniversity.Models;
using ContosoUniversity.DTOs;

namespace ContosoUniversity;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Student, StudentDto>().ReverseMap();
        CreateMap<Course, CourseDto>().ReverseMap();
        CreateMap<Instructor, InstructorDto>().ReverseMap();
        CreateMap<Department, DepartmentDto>().ReverseMap();
        CreateMap<Enrollment, EnrollmentDto>().ReverseMap();
        CreateMap<OfficeAssignment, OfficeAssignmentDto>().ReverseMap();
    }
}
