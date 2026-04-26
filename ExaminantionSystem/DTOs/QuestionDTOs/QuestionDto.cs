namespace ExaminationSystem.DTOs.QuestionDTOs
{
    public class QuestionDto
    {
        public int Id { get; set; }
        public string QuestionText { get; set; }
        public string Level { get; set; }
        public int InstructorId { get; set; }
        public List<ChoiceDto> Choices { get; set; } = new();
    }
}