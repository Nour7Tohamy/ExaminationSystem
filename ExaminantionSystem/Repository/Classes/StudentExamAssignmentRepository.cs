namespace ExaminationSystem.Repository.Classes
{
    public class StudentExamAssignmentRepository : GeneralRepository<StudentExamAssignment>, IStudentExamAssignmentRepository
    {
        public StudentExamAssignmentRepository(ApplicationDbContext db) : base(db) { }

        public async Task AssignExam(int studentId, int examId, int enrollmentId)
        {
            var exists = await _dbset.AnyAsync(a => a.StudentId == studentId && a.ExamId == examId);
            if (exists) return;

            await _dbset.AddAsync(new StudentExamAssignment
            {
                StudentId = studentId,
                ExamId = examId,
                EnrollmentId = enrollmentId
            });
        }

        public async Task<bool> IsAssigned(int studentId, int examId)
            => await _dbset.AnyAsync(a => a.StudentId == studentId && a.ExamId == examId);

        public async Task<bool> HasTakenFinal(int studentId, int courseId)
            => await _dbset
                .Include(a => a.Exam)
                .Where(a => a.StudentId == studentId && a.Exam.CourseId == courseId && a.Exam.ExamType == ExamType.Final)
                .AnyAsync(a => a.IsTaken);

        public async Task<StudentExamAssignment?> GetAssignment(int studentId, int examId)
            => await _dbset.Include(a => a.Exam)
                           .FirstOrDefaultAsync(a => a.StudentId == studentId && a.ExamId == examId);

        public IQueryable<StudentExamAssignment> GetAssignmentsForStudent(int studentId)
            => _dbset.Include(a => a.Exam)
                     .Where(a => a.StudentId == studentId && !a.IsDeleted);
    }
}