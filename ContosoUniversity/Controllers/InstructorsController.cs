using AutoMapper;
using ContosoUniversity.Data;
using ContosoUniversity.DTOs;
using ContosoUniversity.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ContosoUniversity.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InstructorsController : ControllerBase
{
    private readonly SchoolContext _context;
    private readonly IMapper _mapper;

    public InstructorsController(SchoolContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<InstructorDto>>> GetInstructors([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
    {
        var instructors = await _context.Instructors
            .AsNoTracking()
            .Include(i => i.Courses)
            .Include(i => i.OfficeAssignment)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return Ok(_mapper.Map<IEnumerable<InstructorDto>>(instructors));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<InstructorDto>> GetInstructor(int id)
    {
        var instructor = await _context.Instructors
            .AsNoTracking()
            .Include(i => i.Courses)
            .Include(i => i.OfficeAssignment)
            .FirstOrDefaultAsync(i => i.ID == id);

        if (instructor == null) return NotFound();

        return Ok(_mapper.Map<InstructorDto>(instructor));
    }

    [HttpPost]
    public async Task<ActionResult<InstructorDto>> PostInstructor(InstructorDto instructorDto)
    {
        var instructor = _mapper.Map<Instructor>(instructorDto);
        _context.Instructors.Add(instructor);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetInstructor), new { id = instructor.ID }, _mapper.Map<InstructorDto>(instructor));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutInstructor(int id, InstructorDto instructorDto)
    {
        var instructor = await _context.Instructors.FindAsync(id);
        if (instructor == null) return NotFound();

        _mapper.Map(instructorDto, instructor);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteInstructor(int id)
    {
        var instructor = await _context.Instructors.FindAsync(id);
        if (instructor == null) return NotFound();

        _context.Instructors.Remove(instructor);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
