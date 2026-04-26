namespace ExaminationSystem.Repository.Classes
{
    public class QuestionRepository : GeneralRepository<Question>, IQuestionRepository
    {
        private readonly DbSet<ExamQuestion> _examQuestions;

        public QuestionRepository(ApplicationDbContext db) : base(db)
        {
            _examQuestions = db.Set<ExamQuestion>();
        }

        // كل الأسئلة اللي للمدرس ده
        public IQueryable<Question> GetInstructorQuestions(int instructorId)
            => _dbset.Where(q => q.InstructorId == instructorId && !q.IsDeleted);

        // أسئلة بمستوى معين (Simple/Medium/Hard) مع إمكانية تحديد العدد
        public IQueryable<Question> GetQuestionsByLevel(int instructorId, QuestionLevel level, int? take = null)
        {
            var query = _dbset
                .Where(q => q.InstructorId == instructorId && q.Level == level && !q.IsDeleted);

            if (take.HasValue)
                query = query.Take(take.Value);

            return query;
        }

        // أسئلة مرتبطة باختبار معين
        public IQueryable<Question> GetExamQuestions(int examId)
            => _dbset.Where(q => q.ExamQuestions.Any(eq => eq.ExamId == examId) && !q.IsDeleted);

        // إضافة سؤال لاختبار
        public async Task AssignQuestionToExam(int questionId, int examId)
        {
            var exists = await _examQuestions
                .AnyAsync(eq => eq.ExamId == examId && eq.QuestionId == questionId);

            if (!exists)
                await _examQuestions.AddAsync(new ExamQuestion
                {
                    ExamId = examId,
                    QuestionId = questionId
                });
        }

        // إزالة سؤال من اختبار
        public async Task RemoveQuestionFromExam(int questionId, int examId)
        {
            var item = await _examQuestions
                .FirstOrDefaultAsync(eq => eq.ExamId == examId && eq.QuestionId == questionId);

            if (item != null)
                _examQuestions.Remove(item);
        }
    }
}