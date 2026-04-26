namespace ExaminationSystem.Repository.Interface
{
    public interface IStudentExamRepository
    {
        IQueryable<StudentExam> GetAll();
        Task<StudentExam> StartExam(int studentId, int examId);
        Task<bool> CanStudentTakeExam(int studentId, int examId);
        Task SubmitAnswer(int studentExamId, int questionId, int choiceId);
        Task CompleteExam(int studentExamId);
    }
}