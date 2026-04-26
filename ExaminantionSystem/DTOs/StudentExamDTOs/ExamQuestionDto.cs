namespace ExaminationSystem.DTOs.StudentExamDTOs
{
    public class ExamQuestionDto
    {
        public int QuestionId { get; set; }
        public string QuestionText { get; set; }
        public string Level { get; set; }
        public int QuestionOrder { get; set; }
        public List<ChoiceDto> Choices { get; set; } = new();
    }
}