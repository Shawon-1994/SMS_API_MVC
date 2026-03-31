using InterviewMVC.Models.EntityModels;

namespace InterviewMVC.Repository.Interface
{
    public interface IStudentRepository
    {
        Task<List<Student>> GetAllAsync();
        Task<Student?> GetByIdAsync(int id);
        Task AddAsync(Student student);
        Task UpdateAsync(Student student);
        Task DeleteAsync(int id);
        IQueryable<Student> GetAllQueryable();
    }
}