namespace ExaminationSystem.Repository.Classes
{
    public class StudentExamRepository : IStudentExamRepository
    {
        private readonly ApplicationDbContext _db;

        public StudentExamRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public IQueryable<StudentExam> GetAll()
            => _db.StudentExams.Where(se => !se.IsDeleted);

        public async Task<bool> CanStudentTakeExam(int studentId, int examId)
        {
            var assignment = await _db.StudentExamAssignments
                .Include(a => a.Exam)
                .FirstOrDefaultAsync(a => a.StudentId == studentId && a.ExamId == examId && !a.IsDeleted);

            if (assignment == null) return false;
            if (assignment.Exam.ExamType == ExamType.Final && assignment.IsTaken) return false;
            return true;
        }

        public async Task<StudentExam> StartExam(int studentId, int examId)
        {
            var assignment = await _db.StudentExamAssignments
                .FirstAsync(a => a.StudentId == studentId && a.ExamId == examId && !a.IsDeleted);

            var exam = new StudentExam
            {
                StudentExamAssignmentId = assignment.Id,
                StartTime = DateTime.UtcNow
            };

            await _db.StudentExams.AddAsync(exam);
            return exam;
        }

        public async Task SubmitAnswer(int studentExamId, int questionId, int choiceId)
        {
            var choice = await _db.Choices
                .FirstOrDefaultAsync(c => c.Id == choiceId && c.QuestionId == questionId && !c.IsDeleted);

            if (choice == null)
                throw new InvalidOperationException("Invalid choice for this question.");

            var existing = await _db.StudentAnswers
                .FirstOrDefaultAsync(a => a.StudentExamId == studentExamId && a.QuestionId == questionId);

            if (existing != null)
            {
                existing.ChoiceId = choiceId;
                existing.IsCorrect = choice.IsCorrect;
                existing.AnsweredAt = DateTime.UtcNow;
            }
            else
            {
                await _db.StudentAnswers.AddAsync(new StudentAnswer
                {
                    StudentExamId = studentExamId,
                    QuestionId = questionId,
                    ChoiceId = choiceId,
                    IsCorrect = choice.IsCorrect
                });
            }
        }

        public async Task CompleteExam(int studentExamId)
        {
            var exam = await _db.StudentExams
                .Include(e => e.studentExamAssignment).ThenInclude(a => a!.Exam)
                .Include(e => e.StudentAnswers)
                .FirstAsync(e => e.Id == studentExamId);

            exam.EndTime = DateTime.UtcNow;
            exam.IsSubmitted = true;

            // Calculate score proportionally based on MaxScore
            var maxScore = exam.studentExamAssignment?.Exam.MaxScore ?? 0;
            var totalQuestions = exam.StudentAnswers.Count;
            var correctAnswers = exam.StudentAnswers.Count(a => a.IsCorrect);

            exam.Score = totalQuestions > 0
                ? (int)Math.Round((double)correctAnswers / totalQuestions * maxScore)
                : 0;

            _db.StudentExams.Update(exam);
        }
    }
}