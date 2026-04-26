namespace ExaminationSystem.Models.MainModels
{
    public class ApplicationUser : IdentityUser
    {
        public Student? Student { get; set; }
        public Instructor? Instructor { get; set; }
        public bool IsDeleted { get; set; } = false;

    }
}
