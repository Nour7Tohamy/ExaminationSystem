namespace ExaminationSystem.DTOs.CourseDTOs
{
    public class CreateCourseDto
    {
        [Required(ErrorMessage = "Course name is required")]
        [MaxLength(100)]
        public string Name { get; set; }

        [Required(ErrorMessage = "Course code is required")]
        [MaxLength(20)]
        public string CourseCode { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }

        [Required]
        [Range(1, 12, ErrorMessage = "Credit hours must be between 1 and 12")]
        public int CreditHours { get; set; }

        public string? InstructorName { get; set; }

    }
}
