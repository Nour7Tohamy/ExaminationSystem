namespace ExaminationSystem.Repository.Classes
{
    public class StudentAnswerRepository : GeneralRepository<StudentAnswer>, IStudentAnswerRepository
    {
        public StudentAnswerRepository(ApplicationDbContext db) : base(db) { }

        public IQueryable<StudentAnswer> GetByStudentExam(int studentExamId)
            => _dbset.Where(sa => sa.StudentExamId == studentExamId && !sa.IsDeleted);

        public async Task<StudentAnswer?> GetByQuestion(int studentExamId, int questionId)
            => await _dbset.FirstOrDefaultAsync(sa => sa.StudentExamId == studentExamId && sa.QuestionId == questionId && !sa.IsDeleted);
    }
}
