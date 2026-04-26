namespace ExaminationSystem.Services.Interfaces
{
    public interface IExamService
    {
        // Exam CRUD
        Task<ExamDto> GetExamById(int examId, int instructorId);
        Task<ExamDetailsDto> GetExamDetails(int examId, int instructorId);
        Task<IEnumerable<ExamDto>> GetInstructorExams(int instructorId);
        Task<IEnumerable<ExamDto>> GetCourseExams(int courseId, int instructorId);

        Task<ExamDto> CreateManualExam(CreateExamDto dto, int instructorId);
        Task<ExamDto> CreateAutoExam(AutoExamConfigDto dto, int instructorId);

        Task<ExamDto> UpdateExam(UpdateExamDto dto, int instructorId);
        Task<bool> DeleteExam(int examId, int instructorId);


        // Questions Assignment (Manual Mode)
        Task AssignQuestionToExam(int examId, int questionId, int instructorId);
        Task RemoveQuestionFromExam(int examId, int questionId, int instructorId);


        // Results (Instructor views all students results)
        Task<IEnumerable<ExamResultDto>> GetExamResults(int examId, int instructorId);
    }
}