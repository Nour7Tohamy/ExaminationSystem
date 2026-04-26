namespace ExaminationSystem.DTOs.QuestionDTOs
{
    public class QuestionWithAnswerDto
    {
        public int Id { get; set; }
        public string QuestionText { get; set; }
        public string Level { get; set; }
        public List<ChoiceWithAnswerDto> Choices { get; set; } = new();
    }
}