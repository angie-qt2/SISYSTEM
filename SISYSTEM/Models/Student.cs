using System.ComponentModel.DataAnnotations;

namespace SISYSTEM.Models
{
    public class Student
    {
        [Key]
        public int StudentId { get; set; }
        [Required]
        public string StudentNo { get; set; }
        [Required]
        public string FirstName { get; set; }
        [Required]
        public string LastName { get; set; }
        [Required]
        public string Gender { get; set; }
        [Required]
        public int Age { get; set; }
        [Required]
        public string Email { get; set; }

        // Relationship: Belongs to a Course
        [Required]
        public int CourseId { get; set; }
        public Course Course { get; set; }

        // Relationship: Has many Enrollments
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }
}
