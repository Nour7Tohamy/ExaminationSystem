namespace ExaminationSystem.DTOs.ChoiceDTOs
{
    public class ChoiceWithAnswerDto
    {
        public int Id { get; set; }
        public string ChoiceText { get; set; }
        public bool IsCorrect { get; set; }
        public int QuestionId { get; set; }
    }
}