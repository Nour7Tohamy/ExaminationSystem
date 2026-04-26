namespace ExaminationSystem.Models.MainModels
{
    public class Choice : BaseModel
    {
        [Required, MaxLength(500)]
        public string? ChoiceText { get; set; }

        public bool IsCorrect { get; set; }

        [Required]
        public int QuestionId { get; set; }

        public Question Question { get; set; }
    }
}
