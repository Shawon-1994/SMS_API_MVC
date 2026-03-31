using InterviewMVC.Models.EntityModels;

namespace InterviewMVC.Repository.Interface
{
    public interface IDepartmentRepository
    {
        Task<List<Department>> GetAllAsync();
    }
}