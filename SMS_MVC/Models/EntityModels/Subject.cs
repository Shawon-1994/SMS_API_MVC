using System.ComponentModel.DataAnnotations;

namespace InterviewMVC.Models.EntityModels
{
    public class Subject
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = null!;
        public ICollection<Student> Students { get; set; } = new List<Student>();
    }
}
