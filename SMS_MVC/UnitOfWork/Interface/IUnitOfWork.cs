using InterviewMVC.Repository.Interface;

public interface IUnitOfWork : IDisposable
{
    IStudentRepository StudentRepository { get; }
    IDepartmentRepository DepartmentRepository { get; }
    IClassRepository ClassRepository { get; }
    ISubjectRepository SubjectRepository { get; }

    Task<int> CommitAsync();
}