using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace InterviewMVC.Models.EntityModels
{
    public class Student
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = null!;

        [Required]
        public string Email { get; set; } = null!;

        [Required]
        public string PhoneNumber { get; set; } = null!;

        [Range(3, 100)]
        public int Age { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Department is required")]
        public int? DepartmentId { get; set; }

        [Required(ErrorMessage = "Class is required")]
        public int? ClassId { get; set; }

        [Required(ErrorMessage = "Subject is required")]
        public int? SubjectId { get; set; }

        public Department? Department { get; set; }
        public Class? Class { get; set; }
        public Subject? Subject { get; set; }
    }
}
