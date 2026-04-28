using System.ComponentModel.DataAnnotations;

namespace SISYSTEM.Models
{
    public class Subject
    {
        [Key]
        public int SubjectId { get; set; }
        [Required]
        public string SubjectCode { get; set; }
        [Required]
        public string SubjectName { get; set; }
        [Required]
        public int Units { get; set; }

        // Relationship: Taught by an Instructor
        [Required]
        public int InstructorId { get; set; }
        public Instructor Instructor { get; set; }

        // Relationship: Has many Enrollments
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }
}
