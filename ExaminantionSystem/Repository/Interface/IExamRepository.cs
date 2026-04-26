namespace ExaminationSystem.Repository.Interface
{
    public interface IExamRepository : IGeneralRepository<Exam>
    {
        IQueryable<Exam> GetInstructorExams(int instructorId);
        IQueryable<Exam> GetCourseExams(int courseId);
        Task<Exam?> GetExamWithDetails(int examId);
        Task<bool> IsExamOwnedByInstructor(int examId, int instructorId);
    }
}
