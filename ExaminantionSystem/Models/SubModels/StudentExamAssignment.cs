namespace ExaminationSystem.Models.SubModels
{
    public class StudentExamAssignment : BaseModel
    {
        [Required]
        public int StudentId { get; set; }
        public Student Student { get; set; }

        [Required]
        public int ExamId { get; set; }
        public Exam Exam { get; set; }

        [Required]
        public int EnrollmentId { get; set; }
        public Enrollment Enrollment { get; set; }

        public bool IsTaken { get; set; } = false;

        public StudentExam StudentExam { get; set; }
    }
}
