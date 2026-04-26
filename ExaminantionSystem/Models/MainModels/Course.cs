namespace ExaminationSystem.Models.MainModels
{
    public class Course : BaseModel
    {
        public string CourseCode { get; set; }
        public string? Description { get; set; }
        public int CreditHours { get; set; }

        // Foreign Keys
        public int InstructorId { get; set; }

        // Navigation Properties
        public Instructor Instructor { get; set; }
        public ICollection<Exam> Exams { get; set; } = new List<Exam>();
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

        // Navigational Property - Self Relation 
        [InverseProperty("MainCrs")]
        public ICollection<PreRequsitCourse> MainCourse { get; set; }
        [InverseProperty("PreReqCrs")]
        public ICollection<PreRequsitCourse> PreRequsitCourses { get; set; }
    }
}