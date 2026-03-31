using InterviewMVC.Models.EntityModels;

namespace InterviewMVC.Repository.Interface
{
    public interface ISubjectRepository
    {
        Task<List<Subject>> GetAllAsync();
    }
}
