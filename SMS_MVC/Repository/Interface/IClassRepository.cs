using InterviewMVC.Models.EntityModels;

namespace InterviewMVC.Repository.Interface
{
    public interface IClassRepository
    {
        Task<List<Class>> GetAllAsync();
    }
}
