namespace ExaminationSystem.Repository.Interface
{
    public interface IQuestionRepository : IGeneralRepository<Question>
    {
        IQueryable<Question> GetInstructorQuestions(int instructorId);
        IQueryable<Question> GetQuestionsByLevel(int instructorId, QuestionLevel level, int? take = null);
        IQueryable<Question> GetExamQuestions(int examId);

        Task AssignQuestionToExam(int questionId, int examId);
        Task RemoveQuestionFromExam(int questionId, int examId);
    }
}