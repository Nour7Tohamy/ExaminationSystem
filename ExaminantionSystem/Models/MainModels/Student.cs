namespace ExaminationSystem.Models.MainModels
{
    public class Student : BaseModel
    {
        [Required]
        public string UserId { get; set; }
        public ApplicationUser User { get; set; }

        public DateTime? DateOfBirth { get; set; }

        public ICollection<Enrollment> Enrollments { get; set; } 
        public ICollection<StudentExamAssignment> StudentExamAssignments { get; set; }
    }

}
