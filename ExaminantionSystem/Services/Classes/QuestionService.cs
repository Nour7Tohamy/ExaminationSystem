using ExaminationSystem.Exceptions;

namespace ExaminationSystem.Services.Classes
{
    public class QuestionService : IQuestionService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public QuestionService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<QuestionDto> GetQuestionById(int questionId, int instructorId)
        {
            var question = await _unitOfWork.Questions.GetAll()
                .Include(q => q.Choices)
                .FirstOrDefaultAsync(q => q.Id == questionId && q.InstructorId == instructorId);

            if (question == null)
                throw new NotFoundException("Question not found or not yours.");

            return _mapper.Map<QuestionDto>(question);
        }

        public async Task<IEnumerable<QuestionDto>> GetInstructorQuestions(int instructorId)
        {
            var questions = await _unitOfWork.Questions.GetAll()
                .Include(q => q.Choices)
                .Where(q => q.InstructorId == instructorId)
                .ToListAsync();

            return _mapper.Map<IEnumerable<QuestionDto>>(questions);
        }

        public async Task<IEnumerable<QuestionDto>> GetExamQuestions(int examId, int instructorId)
        {
            var exam = await _unitOfWork.Exams.GetAll()
                .FirstOrDefaultAsync(e => e.Id == examId && e.InstructorId == instructorId);
            if (exam == null)
                throw new NotFoundException("Exam not found or not yours.");

            var questions = await _unitOfWork.Questions.GetAll()
                .Include(q => q.Choices)
                .Where(q => q.ExamQuestions.Any(eq => eq.ExamId == examId))
                .ToListAsync();

            return _mapper.Map<IEnumerable<QuestionDto>>(questions);
        }

        public async Task<QuestionDto> CreateQuestion(CreateQuestionDto dto, int instructorId)
        {
            if (!dto.Choices.Any(c => c.IsCorrect))
                throw new InvalidOperationException("At least one choice must be marked as correct.");

            var question = _mapper.Map<Question>(dto);
            question.InstructorId = instructorId;

            _unitOfWork.Questions.Add(question);
            await _unitOfWork.SaveChangesAsync();

            var created = await _unitOfWork.Questions.GetAll()
                .Include(q => q.Choices)
                .FirstAsync(q => q.Id == question.Id);

            return _mapper.Map<QuestionDto>(created);
        }

        public async Task<QuestionDto> UpdateQuestion(UpdateQuestionDto dto, int instructorId)
        {
            var question = await _unitOfWork.Questions.FindAsTracking(q => q.Id == dto.Id);
            if (question == null)
                throw new NotFoundException("Question not found.");

            if (question.InstructorId != instructorId)
                throw new ForbiddenException("You cannot edit this question.");

            _mapper.Map(dto, question);
            _unitOfWork.Questions.Update(question);
            await _unitOfWork.SaveChangesAsync();

            var updated = await _unitOfWork.Questions.GetAll()
                .Include(q => q.Choices)
                .FirstAsync(q => q.Id == question.Id);

            return _mapper.Map<QuestionDto>(updated);
        }

        public async Task<bool> DeleteQuestion(int questionId, int instructorId)
        {
            var question = await _unitOfWork.Questions.FindAsTracking(q => q.Id == questionId);
            if (question == null)
                throw new NotFoundException("Question not found.");

            if (question.InstructorId != instructorId)
                throw new ForbiddenException("You cannot delete this question.");

            _unitOfWork.Questions.SoftDelete(question);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<ChoiceDto> AddChoice(CreateChoiceDto dto, int instructorId)
        {
            var question = await _unitOfWork.Questions.GetAll()
                .FirstOrDefaultAsync(q => q.Id == dto.QuestionId && q.InstructorId == instructorId);
            if (question == null)
                throw new NotFoundException("Question not found or not yours.");

            var choice = _mapper.Map<Choice>(dto);
            _unitOfWork.Choices.Add(choice);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<ChoiceDto>(choice);
        }

        public async Task<ChoiceDto> UpdateChoice(UpdateChoiceDto dto, int instructorId)
        {
            var choice = await _unitOfWork.Choices.FindAsTracking(c => c.Id == dto.Id);
            if (choice == null)
                throw new NotFoundException("Choice not found.");

            var question = await _unitOfWork.Questions.GetAll()
                .FirstOrDefaultAsync(q => q.Id == choice.QuestionId && q.InstructorId == instructorId);
            if (question == null)
                throw new ForbiddenException("You don't own the question this choice belongs to.");

            _mapper.Map(dto, choice);
            _unitOfWork.Choices.Update(choice);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<ChoiceDto>(choice);
        }

        public async Task<bool> DeleteChoice(int choiceId, int instructorId)
        {
            var choice = await _unitOfWork.Choices.FindAsTracking(c => c.Id == choiceId);
            if (choice == null)
                throw new NotFoundException("Choice not found.");

            var question = await _unitOfWork.Questions.GetAll()
                .FirstOrDefaultAsync(q => q.Id == choice.QuestionId && q.InstructorId == instructorId);
            if (question == null)
                throw new ForbiddenException("You don't own the question this choice belongs to.");

            _unitOfWork.Choices.SoftDelete(choice);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }
    }
}