namespace ExaminationSystem.UnitOfWorks
{
    public interface IUnitOfWork : IDisposable
    {
        ICourseRepository Courses { get; }
        IExamRepository Exams { get; }
        IQuestionRepository Questions { get; }
        IStudentExamRepository StudentExams { get; }
        IStudentExamAssignmentRepository StudentExamAssignments { get; }
        IGeneralRepository<Student> Students { get; }
        IGeneralRepository<Instructor> Instructors { get; }
        IGeneralRepository<Choice> Choices { get; }
        IGeneralRepository<ExamQuestion> ExamQuestions { get; }
        IStudentAnswerRepository StudentAnswers { get; }
        IUserRepository Users { get; }
        Task<int> SaveChangesAsync();
    }
}