namespace ExaminationSystem.Models.MainModels
{
    public class Instructor : BaseModel
    {
        [Required]
        public string UserId { get; set; }
        public ApplicationUser User { get; set; }

        public string Specialization { get; set; }

        public ICollection<Course> Courses { get; set; } 
        public ICollection<Question> Questions { get; set; }
    }

}
