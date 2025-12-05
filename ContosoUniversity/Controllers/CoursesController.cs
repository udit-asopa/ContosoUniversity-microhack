using AutoMapper;
using ContosoUniversity.Data;
using ContosoUniversity.DTOs;
using ContosoUniversity.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ContosoUniversity.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CoursesController : ControllerBase
{
    private readonly SchoolContext _context;
    private readonly IMapper _mapper;

    public CoursesController(SchoolContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CourseDto>>> GetCourses([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
    {
        var courses = await _context.Courses
            .AsNoTracking()
            .Include(c => c.Department)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return Ok(_mapper.Map<IEnumerable<CourseDto>>(courses));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CourseDto>> GetCourse(int id)
    {
        var course = await _context.Courses
            .AsNoTracking()
            .Include(c => c.Department)
            .FirstOrDefaultAsync(c => c.CourseID == id);

        if (course == null) return NotFound();

        return Ok(_mapper.Map<CourseDto>(course));
    }

    [HttpPost]
    public async Task<ActionResult<CourseDto>> PostCourse(CourseDto courseDto)
    {
        var course = _mapper.Map<Course>(courseDto);
        _context.Courses.Add(course);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetCourse), new { id = course.CourseID }, _mapper.Map<CourseDto>(course));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutCourse(int id, CourseDto courseDto)
    {
        var course = await _context.Courses.FindAsync(id);
        if (course == null) return NotFound();

        _mapper.Map(courseDto, course);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCourse(int id)
    {
        var course = await _context.Courses.FindAsync(id);
        if (course == null) return NotFound();

        _context.Courses.Remove(course);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
