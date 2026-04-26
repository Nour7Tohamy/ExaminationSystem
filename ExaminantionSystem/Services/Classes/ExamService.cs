using ExaminationSystem.Exceptions;

namespace ExaminationSystem.Services.Classes
{
    public class ExamService : IExamService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IExamRepository _repoExam;
        private readonly IQuestionRepository _repoQuestion;

        public ExamService(IUnitOfWork unitOfWork, IMapper mapper, IExamRepository repository, IQuestionRepository repoQuestion)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _repoExam = repository;
            _repoQuestion = repoQuestion;
        }

        public async Task<ExamDto> GetExamById(int examId, int instructorId)
        {
            var exam = await _unitOfWork.Exams.GetAll()
                .Include(e => e.Course)
                .Include(e => e.Instructor)
                .FirstOrDefaultAsync(e => e.Id == examId && e.InstructorId == instructorId);

            if (exam == null)
                throw new NotFoundException("Exam not found or you don't have permission.");

            return _mapper.Map<ExamDto>(exam);
        }

        public async Task<IEnumerable<ExamDto>> GetCourseExams(int courseId, int instructorId)
        {
            var exams = await _unitOfWork.Exams.GetAll()
                .Include(e => e.Course)
                .Include(e => e.Instructor)
                .Where(e => e.CourseId == courseId && e.InstructorId == instructorId)
                .ToListAsync();

            return _mapper.Map<IEnumerable<ExamDto>>(exams);
        }

        public async Task<ExamDetailsDto> GetExamDetails(int examId, int instructorId)
        {
            var exam = await _repoExam.GetExamWithDetails(examId);
            if (exam == null)
                throw new NotFoundException("Exam not found.");

            if (exam.InstructorId != instructorId)
                throw new ForbiddenException("You are not allowed to view this exam.");

            var dto = _mapper.Map<ExamDetailsDto>(exam);

            // Add statistics
            var assignments = await _unitOfWork.StudentExamAssignments.GetAll()
                .Where(a => a.ExamId == examId)
                .ToListAsync();

            dto.TotalStudentsAssigned = assignments.Count;
            dto.TotalStudentsTaken = assignments.Count(a => a.IsTaken);

            if (dto.TotalStudentsTaken > 0)
            {
                var scores = await _unitOfWork.StudentExams.GetAll()
                    .Where(se => se.studentExamAssignment!.ExamId == examId && se.IsSubmitted)
                    .Select(se => (double)se.Score)
                    .ToListAsync();
                dto.AverageScore = scores.Any() ? scores.Average() : null;
            }

            return dto;
        }

        public async Task<IEnumerable<ExamDto>> GetInstructorExams(int instructorId)
        {
            var exams = await _unitOfWork.Exams.GetAll()
                .Include(e => e.Course)
                .Include(e => e.Instructor)
                .Where(e => e.InstructorId == instructorId)
                .ToListAsync();

            return _mapper.Map<IEnumerable<ExamDto>>(exams);
        }

        public async Task AssignQuestionToExam(int examId, int questionId, int instructorId)
        {
            var exam = await _unitOfWork.Exams.GetAll()
                .FirstOrDefaultAsync(e => e.Id == examId && e.InstructorId == instructorId);
            if (exam == null)
                throw new NotFoundException("Exam not found or you don't have permission.");

            var question = await _unitOfWork.Questions.GetAll()
                .FirstOrDefaultAsync(q => q.Id == questionId && q.InstructorId == instructorId);
            if (question == null)
                throw new NotFoundException("Question not found or not yours.");

            var alreadyAssigned = await _unitOfWork.ExamQuestions.GetAll()
                .AnyAsync(eq => eq.ExamId == examId && eq.QuestionId == questionId);

            if (alreadyAssigned)
                throw new InvalidOperationException("This question is already assigned to the exam.");

            await _repoQuestion.AssignQuestionToExam(questionId, examId);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task RemoveQuestionFromExam(int examId, int questionId, int instructorId)
        {
            var exam = await _unitOfWork.Exams.GetAll()
                .FirstOrDefaultAsync(e => e.Id == examId && e.InstructorId == instructorId);
            if (exam == null)
                throw new NotFoundException("Exam not found or you don't have permission.");

            var questionAssignment = await _unitOfWork.ExamQuestions.GetAll()
                .AnyAsync(eq => eq.ExamId == examId && eq.QuestionId == questionId);

            if (!questionAssignment)
                throw new NotFoundException("This question is not assigned to the exam.");

            await _repoQuestion.RemoveQuestionFromExam(questionId, examId);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<ExamDto> CreateManualExam(CreateExamDto dto, int instructorId)
        {
            var course = await _unitOfWork.Courses.GetAll()
                .FirstOrDefaultAsync(c => c.Id == dto.CourseId && c.InstructorId == instructorId);
            if (course == null)
                throw new NotFoundException("Course not found or you don't have permission.");

            var exam = _mapper.Map<Exam>(dto);
            exam.InstructorId = instructorId;
            exam.IsAutoGenerated = false;

            _unitOfWork.Exams.Add(exam);
            await _unitOfWork.SaveChangesAsync();

            var created = await _unitOfWork.Exams.GetAll()
                .Include(e => e.Course).Include(e => e.Instructor)
                .FirstAsync(e => e.Id == exam.Id);

            return _mapper.Map<ExamDto>(created);
        }

        public async Task<ExamDto> CreateAutoExam(AutoExamConfigDto dto, int instructorId)
        {
            var course = await _unitOfWork.Courses.GetAll()
                .FirstOrDefaultAsync(c => c.Id == dto.CourseId && c.InstructorId == instructorId);
            if (course == null)
                throw new NotFoundException("Course not found or you don't have permission.");

            // Validate percentages sum to 100
            var totalPct = dto.SimpleQuestionsPercentage + dto.MediumQuestionsPercentage + dto.HardQuestionsPercentage;
            if (totalPct != 100)
                throw new InvalidOperationException("Question level percentages must sum to 100.");

            // Calculate balanced question counts
            int simpleCount = (int)Math.Round(dto.TotalQuestions * dto.SimpleQuestionsPercentage / 100.0);
            int hardCount = (int)Math.Round(dto.TotalQuestions * dto.HardQuestionsPercentage / 100.0);
            int mediumCount = dto.TotalQuestions - simpleCount - hardCount; // remainder to medium

            // Fetch questions per level randomly
            var simpleQuestions = await _repoQuestion.GetQuestionsByLevel(instructorId, QuestionLevel.Simple)
                .OrderBy(_ => Guid.NewGuid()).Take(simpleCount).ToListAsync();
            var mediumQuestions = await _repoQuestion.GetQuestionsByLevel(instructorId, QuestionLevel.Medium)
                .OrderBy(_ => Guid.NewGuid()).Take(mediumCount).ToListAsync();
            var hardQuestions = await _repoQuestion.GetQuestionsByLevel(instructorId, QuestionLevel.Hard)
                .OrderBy(_ => Guid.NewGuid()).Take(hardCount).ToListAsync();

            var allQuestions = simpleQuestions.Concat(mediumQuestions).Concat(hardQuestions).ToList();

            if (allQuestions.Count < dto.TotalQuestions)
                throw new InvalidOperationException(
                    $"Not enough questions available. Found {allQuestions.Count} / {dto.TotalQuestions} required. " +
                    $"(Simple: {simpleQuestions.Count}/{simpleCount}, Medium: {mediumQuestions.Count}/{mediumCount}, Hard: {hardQuestions.Count}/{hardCount})");

            var exam = new Exam
            {
                Name = dto.Name,
                ExamType = (ExamType)dto.ExamType,
                NumberOfQuestions = dto.TotalQuestions,
                MaxScore = dto.MaxScore,
                DurationInMinutes = dto.DurationInMinutes,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                CourseId = dto.CourseId,
                InstructorId = instructorId,
                IsAutoGenerated = true,
                ExamQuestions = allQuestions.Select((q, i) => new ExamQuestion
                {
                    QuestionId = q.Id,
                    QuestionOrder = i + 1
                }).ToList()
            };

            _unitOfWork.Exams.Add(exam);
            await _unitOfWork.SaveChangesAsync();

            var created = await _unitOfWork.Exams.GetAll()
                .Include(e => e.Course).Include(e => e.Instructor)
                .FirstAsync(e => e.Id == exam.Id);

            return _mapper.Map<ExamDto>(created);
        }

        public async Task<ExamDto> UpdateExam(UpdateExamDto dto, int instructorId)
        {
            var exam = await _unitOfWork.Exams.FindAsTracking(e => e.Id == dto.Id);
            if (exam == null)
                throw new NotFoundException("Exam not found.");

            if (exam.InstructorId != instructorId)
                throw new ForbiddenException("You cannot edit this exam.");

            _mapper.Map(dto, exam);
            _unitOfWork.Exams.Update(exam);
            await _unitOfWork.SaveChangesAsync();

            var updated = await _unitOfWork.Exams.GetAll()
                .Include(e => e.Course).Include(e => e.Instructor)
                .FirstAsync(e => e.Id == exam.Id);

            return _mapper.Map<ExamDto>(updated);
        }

        public async Task<bool> DeleteExam(int examId, int instructorId)
        {
            var exam = await _unitOfWork.Exams.FindAsTracking(e => e.Id == examId);
            if (exam == null)
                throw new NotFoundException("Exam not found.");

            if (exam.InstructorId != instructorId)
                throw new ForbiddenException("You cannot delete this exam.");

            _unitOfWork.Exams.SoftDelete(exam);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<IEnumerable<ExamResultDto>> GetExamResults(int examId, int instructorId)
        {
            var exam = await _unitOfWork.Exams.GetAll()
                .FirstOrDefaultAsync(e => e.Id == examId && e.InstructorId == instructorId);
            if (exam == null)
                throw new NotFoundException("Exam not found or you don't have permission.");

            var studentExams = await _unitOfWork.StudentExams.GetAll()
                .Include(se => se.studentExamAssignment!)
                    .ThenInclude(a => a.Student)
                        .ThenInclude(s => s.User)
                .Include(se => se.StudentAnswers)
                .Where(se => se.studentExamAssignment!.ExamId == examId && se.IsSubmitted)
                .ToListAsync();

            return studentExams.Select(se =>
            {
                var student = se.studentExamAssignment?.Student;
                var correct = se.StudentAnswers.Count(a => a.IsCorrect);
                var wrong = se.StudentAnswers.Count(a => !a.IsCorrect);
                var pct = exam.MaxScore > 0 ? Math.Round((double)se.Score / exam.MaxScore * 100, 2) : 0;

                return new ExamResultDto
                {
                    ExamId = examId,
                    ExamName = exam.Name!,
                    StudentId = student?.Id ?? 0,
                    StudentName = student?.Name ?? "Unknown",
                    Score = se.Score,
                    MaxScore = exam.MaxScore,
                    Percentage = pct,
                    Grade = CalculateGrade(pct),
                    Passed = pct >= 50,
                    StartTime = se.StartTime,
                    EndTime = se.EndTime,
                    Duration = se.Duration,
                    TotalQuestions = se.StudentAnswers.Count,
                    CorrectAnswers = correct,
                    WrongAnswers = wrong
                };
            });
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