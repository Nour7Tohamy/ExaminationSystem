using ExaminationSystem.DTOs.StudentExamDTOs;

namespace ExaminationSystem.Services.Interfaces
{
    public interface IStudentExamService
    {
 
        // Validation
        // (Quiz: can take many, Final: can take only one)
 
        Task<bool> CanStudentTakeExam(int studentId, int examId);

 
        // Exam Flow
         Task<StartExamResponseDto> StartExam(int studentId, int examId);
        Task SubmitAnswer(SubmitAnswerDto dto, int studentId);
        Task<StudentExamResultDto> CompleteExam(int studentExamId, int studentId);

 
        // Student Views
         Task<IEnumerable<StudentExamListDto>> GetStudentExams(int studentId);
        Task<StudentExamResultDto> GetExamResult(int studentExamId, int studentId);
    }
}