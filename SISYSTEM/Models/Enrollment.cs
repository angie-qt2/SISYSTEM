using System.ComponentModel.DataAnnotations;

namespace SISYSTEM.Models
{
    public class Enrollment
    {
        [Key]
        public int EnrollmentId { get; set; }
        [Required]
        public string Semester { get; set; }
        [Required]
        public double Grade { get; set; }

        // Relationship: Links Student to Subject
        [Required]
        public int StudentId { get; set; }
        public Student Student { get; set; }

        [Required]
        public int SubjectId { get; set; }
        public Subject Subject { get; set; }
    }
}
