namespace ExaminationSystem.Repository.Interface
{
    public interface IStudentAnswerRepository : IGeneralRepository<StudentAnswer>
    {
        IQueryable<StudentAnswer> GetByStudentExam(int studentExamId);
        Task<StudentAnswer?> GetByQuestion(int studentExamId, int questionId);
    }
}
