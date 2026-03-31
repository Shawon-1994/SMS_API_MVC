// Controllers/StudentsApiController.cs
using InterviewMVC.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]")]
[ApiController]
public class StudentsApiController : ControllerBase
{
    private readonly IStudentService _studentService;

    public StudentsApiController(IStudentService studentService)
    {
        _studentService = studentService;
    }

    // 🔥 PAGED API
    [HttpGet("paged")]
    public async Task<IActionResult> GetPaged(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null,
        [FromQuery] int? departmentId = null,
        [FromQuery] int? classId = null,
        [FromQuery] int? subjectId = null)
    {
        var result = await _studentService.GetStudentsPagedAsync(
            pageNumber, pageSize, search, departmentId, classId, subjectId);

        return Ok(result);
    }

    // ➕ ADD
    [HttpPost]
    public async Task<IActionResult> Add(CreateStudentViewModel model)
    {
        var student = await _studentService.AddStudentAsync(model);
        return Ok(student);
    }

    // 🔍 GET BY ID
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var student = await _studentService.GetStudentByIdAsync(id);
        if (student == null) return NotFound();

        return Ok(student);
    }

    // ✏ UPDATE
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, CreateStudentViewModel model)
    {
        model.Id = id;
        await _studentService.UpdateStudentAsync(model);
        return Ok();
    }

    // ❌ DELETE
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _studentService.DeleteStudentAsync(id);
        return Ok();
    }
}