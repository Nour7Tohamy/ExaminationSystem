using ExaminationSystem.Exceptions;

namespace ExaminationSystem.Services.Classes
{
    public class StudentExamService : IStudentExamService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public StudentExamService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<bool> CanStudentTakeExam(int studentId, int examId)
            => await _unitOfWork.StudentExams.CanStudentTakeExam(studentId, examId);

        public async Task<StartExamResponseDto> StartExam(int studentId, int examId)
        {
            if (!await _unitOfWork.StudentExams.CanStudentTakeExam(studentId, examId))
                throw new InvalidOperationException("You cannot take this exam. Either you're not assigned, or you've already taken this final exam.");

            // Check if exam is active
            var exam = await _unitOfWork.Exams.GetAll()
                .Include(e => e.ExamQuestions).ThenInclude(eq => eq.Question).ThenInclude(q => q.Choices)
                .FirstOrDefaultAsync(e => e.Id == examId);

            if (exam == null)
                throw new NotFoundException("Exam not found.");

            if (!exam.IsActive)
                throw new InvalidOperationException("This exam is not currently active.");

            // Check if student already started (but not submitted)
            var assignment = await _unitOfWork.StudentExamAssignments.GetAssignment(studentId, examId);
            if (assignment == null)
                throw new NotFoundException("Exam assignment not found.");

            var existingExam = await _unitOfWork.StudentExams.GetAll()
                .FirstOrDefaultAsync(se => se.StudentExamAssignmentId == assignment.Id && !se.IsSubmitted);

            if (existingExam != null)
            {
                // Resume existing exam
                var questions = exam.ExamQuestions.OrderBy(eq => eq.QuestionOrder).ToList();
                return new StartExamResponseDto
                {
                    StudentExamId = existingExam.Id,
                    ExamId = examId,
                    ExamName = exam.Name!,
                    DurationInMinutes = exam.DurationInMinutes,
                    StartTime = existingExam.StartTime,
                    Questions = questions.Select(eq => new ExamQuestionDto
                    {
                        QuestionId = eq.QuestionId,
                        QuestionText = eq.Question.QuestionText,
                        Level = eq.Question.Level.ToString(),
                        QuestionOrder = eq.QuestionOrder,
                        Choices = eq.Question.Choices.Select(c => new ChoiceDto
                        {
                            Id = c.Id,
                            ChoiceText = c.ChoiceText!,
                            QuestionId = c.QuestionId
                        }).ToList()
                    }).ToList()
                };
            }

            // Start new exam
            var studentExam = await _unitOfWork.StudentExams.StartExam(studentId, examId);
            await _unitOfWork.SaveChangesAsync();

            var examQuestions = exam.ExamQuestions.OrderBy(eq => eq.QuestionOrder).ToList();

            return new StartExamResponseDto
            {
                StudentExamId = studentExam.Id,
                ExamId = examId,
                ExamName = exam.Name!,
                DurationInMinutes = exam.DurationInMinutes,
                StartTime = studentExam.StartTime,
                Questions = examQuestions.Select(eq => new ExamQuestionDto
                {
                    QuestionId = eq.QuestionId,
                    QuestionText = eq.Question.QuestionText,
                    Level = eq.Question.Level.ToString(),
                    QuestionOrder = eq.QuestionOrder,
                    Choices = eq.Question.Choices.Select(c => new ChoiceDto
                    {
                        Id = c.Id,
                        ChoiceText = c.ChoiceText!,
                        QuestionId = c.QuestionId
                    }).ToList()
                }).ToList()
            };
        }

        public async Task SubmitAnswer(SubmitAnswerDto dto, int studentId)
        {
            // Validate the StudentExam belongs to this student
            var studentExam = await _unitOfWork.StudentExams.GetAll()
                .Include(se => se.studentExamAssignment)
                .FirstOrDefaultAsync(se => se.Id == dto.StudentExamId);

            if (studentExam == null)
                throw new NotFoundException("Exam session not found.");

            if (studentExam.studentExamAssignment?.StudentId != studentId)
                throw new ForbiddenException("You cannot submit answers for this exam.");

            if (studentExam.IsSubmitted)
                throw new InvalidOperationException("This exam has already been submitted.");

            await _unitOfWork.StudentExams.SubmitAnswer(dto.StudentExamId, dto.QuestionId, dto.ChoiceId);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<StudentExamResultDto> CompleteExam(int studentExamId, int studentId)
        {
            var studentExam = await _unitOfWork.StudentExams.GetAll()
                .Include(se => se.studentExamAssignment).ThenInclude(a => a!.Exam)
                .FirstOrDefaultAsync(se => se.Id == studentExamId);

            if (studentExam == null)
                throw new NotFoundException("Exam session not found.");

            if (studentExam.studentExamAssignment?.StudentId != studentId)
                throw new ForbiddenException("You cannot complete this exam.");

            if (studentExam.IsSubmitted)
                throw new InvalidOperationException("This exam has already been submitted.");

            await _unitOfWork.StudentExams.CompleteExam(studentExamId);

            // Mark assignment as taken
            var assignment = await _unitOfWork.StudentExamAssignments.FindAsTracking(a => a.Id == studentExam.StudentExamAssignmentId);
            if (assignment != null)
            {
                assignment.IsTaken = true;
                _unitOfWork.StudentExamAssignments.Update(assignment);
            }

            await _unitOfWork.SaveChangesAsync();

            return await GetExamResult(studentExamId, studentId);
        }

        public async Task<IEnumerable<StudentExamListDto>> GetStudentExams(int studentId)
        {
            var exams = await _unitOfWork.StudentExams.GetAll()
                .Include(se => se.studentExamAssignment).ThenInclude(a => a!.Exam).ThenInclude(e => e.Course)
                .Where(se => se.studentExamAssignment!.StudentId == studentId)
                .ToListAsync();

            return _mapper.Map<IEnumerable<StudentExamListDto>>(exams);
        }

        public async Task<StudentExamResultDto> GetExamResult(int studentExamId, int studentId)
        {
            var studentExam = await _unitOfWork.StudentExams.GetAll()
                .Include(se => se.studentExamAssignment).ThenInclude(a => a!.Exam).ThenInclude(e => e.Course)
                .Include(se => se.StudentAnswers)
                .FirstOrDefaultAsync(se => se.Id == studentExamId);

            if (studentExam == null)
                throw new NotFoundException("Exam result not found.");

            if (studentExam.studentExamAssignment?.StudentId != studentId)
                throw new ForbiddenException("You cannot view this result.");

            if (!studentExam.IsSubmitted)
                throw new InvalidOperationException("Exam has not been submitted yet.");

            var exam = studentExam.studentExamAssignment!.Exam;
            var correct = studentExam.StudentAnswers.Count(a => a.IsCorrect);
            var wrong = studentExam.StudentAnswers.Count(a => !a.IsCorrect);
            var pct = exam.MaxScore > 0 ? Math.Round((double)studentExam.Score / exam.MaxScore * 100, 2) : 0;

            return new StudentExamResultDto
            {
                StudentExamId = studentExam.Id,
                ExamId = exam.Id,
                ExamName = exam.Name!,
                ExamType = exam.ExamType.ToString(),
                CourseName = exam.Course?.Name ?? "",
                Score = studentExam.Score,
                MaxScore = exam.MaxScore,
                Percentage = pct,
                Grade = CalculateGrade(pct),
                Passed = pct >= 50,
                TotalQuestions = studentExam.StudentAnswers.Count,
                CorrectAnswers = correct,
                WrongAnswers = wrong,
                StartTime = studentExam.StartTime,
                EndTime = studentExam.EndTime,
                Duration = studentExam.Duration
            };
        }

        private static string CalculateGrade(double pct) => pct switch
        {
            >= 95 => "A+",
            >= 90 => "A",
            >= 85 => "B+",
            >= 80 => "B",
            >= 75 => "C+",
            >= 70 => "C",
            >= 60 => "D",
            _ => "F"
        };
    }
}