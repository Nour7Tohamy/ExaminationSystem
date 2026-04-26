namespace ExaminationSystem.Models.SubModels
{
    public class Enrollment : BaseModel
    {
        public DateTime EnrollmentDate { get; set; } = DateTime.Now;

        [Required]
        public int StudentId { get; set; }
        public Student Student { get; set; }

        [Required]
        public int CourseId { get; set; }
        public Course Course { get; set; }
    }
}
