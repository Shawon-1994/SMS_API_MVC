// Repository/Implementation/StudentRepository.cs
using InterviewMVC.Data;
using InterviewMVC.Models.EntityModels;
using InterviewMVC.Repository.Interface;
using Microsoft.EntityFrameworkCore;

public class StudentRepository : IStudentRepository
{
    private readonly AppDbContext _context;

    public StudentRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Student>> GetAllAsync()
    {
        return await _context.Students
            .Include(s => s.Department)
            .ToListAsync();
    }

    public async Task<Student?> GetByIdAsync(int id)
    {
        return await _context.Students
            .Include(s => s.Department)
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task AddAsync(Student student)
    {
        await _context.Students.AddAsync(student);
    }

    public async Task UpdateAsync(Student student)
    {
        _context.Students.Update(student);
        await Task.CompletedTask;
    }

    public async Task DeleteAsync(int id)
    {
        var student = await _context.Students.FindAsync(id);
        if (student != null)
            _context.Students.Remove(student);
    }

    // 🔥 IMPORTANT PART
    public IQueryable<Student> GetAllQueryable()
    {
        return _context.Students
            .Include(s => s.Department)
            .Include(s => s.Class)
            .Include(s => s.Subject)
            .AsQueryable();
    }
}