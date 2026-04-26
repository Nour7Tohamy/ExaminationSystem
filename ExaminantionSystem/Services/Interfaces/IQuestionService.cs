using ExaminationSystem.DTOs.ChoiceDTOs;
using ExaminationSystem.DTOs.QuestionDTOs;

namespace ExaminationSystem.Services.Interfaces
{
    public interface IQuestionService
    {
 
        // Questions CRUD
         Task<QuestionDto> GetQuestionById(int questionId, int instructorId);
        Task<IEnumerable<QuestionDto>> GetInstructorQuestions(int instructorId);
        Task<IEnumerable<QuestionDto>> GetExamQuestions(int examId, int instructorId);

        Task<QuestionDto> CreateQuestion(CreateQuestionDto dto, int instructorId);
        Task<QuestionDto> UpdateQuestion(UpdateQuestionDto dto, int instructorId);
        Task<bool> DeleteQuestion(int questionId, int instructorId);

 
        // Choices CRUD
         Task<ChoiceDto> AddChoice(CreateChoiceDto dto, int instructorId);
        Task<ChoiceDto> UpdateChoice(UpdateChoiceDto dto, int instructorId);
        Task<bool> DeleteChoice(int choiceId, int instructorId);
    }
}