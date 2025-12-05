using AutoMapper;
using ContosoUniversity.Data;
using ContosoUniversity.DTOs;
using ContosoUniversity.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ContosoUniversity.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DepartmentsController : ControllerBase
{
    private readonly SchoolContext _context;
    private readonly IMapper _mapper;

    public DepartmentsController(SchoolContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<DepartmentDto>>> GetDepartments([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
    {
        var departments = await _context.Departments
            .AsNoTracking()
            .Include(d => d.Administrator)
            .Include(d => d.Courses)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return Ok(_mapper.Map<IEnumerable<DepartmentDto>>(departments));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<DepartmentDto>> GetDepartment(int id)
    {
        var department = await _context.Departments
            .AsNoTracking()
            .Include(d => d.Administrator)
            .Include(d => d.Courses)
            .FirstOrDefaultAsync(d => d.DepartmentID == id);

        if (department == null) return NotFound();

        return Ok(_mapper.Map<DepartmentDto>(department));
    }

    [HttpPost]
    public async Task<ActionResult<DepartmentDto>> PostDepartment(DepartmentDto departmentDto)
    {
        var department = _mapper.Map<Department>(departmentDto);
        _context.Departments.Add(department);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetDepartment), new { id = department.DepartmentID }, _mapper.Map<DepartmentDto>(department));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutDepartment(int id, DepartmentDto departmentDto)
    {
        var department = await _context.Departments.FindAsync(id);
        if (department == null) return NotFound();

        _mapper.Map(departmentDto, department);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteDepartment(int id)
    {
        var department = await _context.Departments.FindAsync(id);
        if (department == null) return NotFound();

        _context.Departments.Remove(department);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
