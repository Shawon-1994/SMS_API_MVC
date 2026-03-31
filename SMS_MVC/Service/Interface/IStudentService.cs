// Services/Interface/IStudentService.cs

using InterviewMVC.Models.EntityModels;
using InterviewMVC.Models.ViewModels;

public interface IStudentService
{
    // 🔥 MVC জন্য (View use)
    Task<List<StudentDtos>> GetAllStudentsAsync();
    Task<CreateStudentViewModel> GetCreateStudentDataAsync();
    Task<CreateStudentViewModel?> GetEditStudentDataAsync(int id);

    // 🔥 API + Common
    Task<PagedResult<StudentDtos>> GetStudentsPagedAsync(
        int pageNumber,
        int pageSize,
        string? search,
        int? departmentId,
        int? classId,
        int? subjectId);

    Task<Student?> GetStudentByIdAsync(int id);
    Task<Student> AddStudentAsync(CreateStudentViewModel model);
    Task UpdateStudentAsync(CreateStudentViewModel model);
    Task DeleteStudentAsync(int id);
}