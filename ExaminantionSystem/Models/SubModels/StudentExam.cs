namespace ExaminationSystem.Models.SubModels
{
    public class StudentExam : BaseModel
    {
        [Required]
        public int StudentExamAssignmentId { get; set; }
        public StudentExamAssignment? studentExamAssignment { get; set; }

        public DateTime StartTime { get; set; }
        public DateTime? EndTime { get; set; }
       
        [NotMapped]
        public TimeSpan Duration =>
        (EndTime ?? DateTime.UtcNow) - StartTime;

        public bool IsSubmitted { get; set; } = false;

        [Range(0, 1000)]
        public int Score { get; set; }  

        public ICollection<StudentAnswer> StudentAnswers { get; set; } = new List<StudentAnswer>();
    }
}
