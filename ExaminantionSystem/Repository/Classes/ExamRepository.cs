namespace ExaminationSystem.Repository.Classes
{
    public class ExamRepository : GeneralRepository<Exam>, IExamRepository
    {
        public ExamRepository(ApplicationDbContext db) : base(db) { }

        public IQueryable<Exam> GetInstructorExams(int instructorId)
            => _dbset.Where(e => e.InstructorId == instructorId && !e.IsDeleted);

        public IQueryable<Exam> GetCourseExams(int courseId)
            => _dbset.Where(e => e.CourseId == courseId && !e.IsDeleted);

        public async Task<Exam?> GetExamWithDetails(int examId)
            => await _dbset.Include(e => e.Course)
                           .Include(e => e.Instructor)
                           .Include(e => e.ExamQuestions)
                               .ThenInclude(eq => eq.Question)
                           .FirstOrDefaultAsync(e => e.Id == examId && !e.IsDeleted);

        public async Task<bool> IsExamOwnedByInstructor(int examId, int instructorId)
            => await _dbset.AnyAsync(e => e.Id == examId && e.InstructorId == instructorId && !e.IsDeleted);
    }
}