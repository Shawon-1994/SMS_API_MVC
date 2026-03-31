using InterviewMVC.Data;
using InterviewMVC.Repository.Implemantation;
using InterviewMVC.Repository.Implementation;
using InterviewMVC.Repository.Interface;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public IStudentRepository StudentRepository { get; }
    public IDepartmentRepository DepartmentRepository { get; }
    public IClassRepository ClassRepository { get; }
    public ISubjectRepository SubjectRepository { get; }

    public UnitOfWork(AppDbContext context)
    {
        _context = context;

        StudentRepository = new StudentRepository(_context);
        DepartmentRepository = new DepartmentRepository(_context);
        ClassRepository = new ClassRepository(_context);
        SubjectRepository = new SubjectRepository(_context);

    }
    public async Task<int> CommitAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}