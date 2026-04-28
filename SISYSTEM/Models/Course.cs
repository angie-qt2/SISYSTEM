using System.ComponentModel.DataAnnotations;

namespace SISYSTEM.Models
{
    public class Course
    {
        [Key]
        public int CourseId { get; set; }
        [Required]
        public string Code { get; set; }
        [Required]
        public string Title { get; set; }
        [Required]
        public int Units { get; set; }

        // Relationship: Belongs to Department
        [Required]
        public int DepartmentId { get; set; }
        public Department Department { get; set; }

        // Relationship: Has many Students
        public ICollection<Student> Students { get; set; } = new List<Student>();
    }
}
