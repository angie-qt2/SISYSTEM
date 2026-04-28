using System.ComponentModel.DataAnnotations;

namespace SISYSTEM.Models
{
    public class Instructor
    {
        [Key]
        public int InstructorId { get; set; }
        [Required]
        public string EmployeeNo { get; set; }
        [Required]
        public string FirstName { get; set; }
        [Required]
        public string LastName { get; set; }
        [Required]
        public string Email { get; set; }

        // Relationship: Belongs to Department
        [Required]
        public int DepartmentId { get; set; }
        public Department Department { get; set; }

        // Relationship: Teaches many Subjects
        public ICollection<Subject> Subjects { get; set; } = new List<Subject>();
    }
}
