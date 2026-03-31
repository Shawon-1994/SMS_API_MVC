using InterviewMVC.Models.EntityModels;

namespace InterviewMVC.Models.ViewModels
{
    public class CreateStudentViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public int Age { get; set; }

        public int? DepartmentId { get; set; }
        public int? ClassId { get; set; }
        public int? SubjectId { get; set; }

        public List<Department>? Departments { get; set; }
        public List<Class>? Classes { get; set; }
        public List<Subject>? Subjects { get; set; }
    }
}
