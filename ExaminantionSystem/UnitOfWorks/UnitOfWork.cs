namespace ExaminationSystem.UnitOfWorks
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _db;

        public ICourseRepository Courses { get; }
        public IExamRepository Exams { get; }
        public IQuestionRepository Questions { get; }
        public IStudentExamRepository StudentExams { get; }
        public IStudentExamAssignmentRepository StudentExamAssignments { get; }
        public IGeneralRepository<Student> Students { get; }
        public IGeneralRepository<Instructor> Instructors { get; }
        public IGeneralRepository<Choice> Choices { get; }
        public IGeneralRepository<ExamQuestion> ExamQuestions { get; }
        public IStudentAnswerRepository StudentAnswers { get; }
        public IUserRepository Users { get; }

        public UnitOfWork(ApplicationDbContext db)
        {
            _db = db;
            Courses = new CourseRepository(db);
            Exams = new ExamRepository(db);
            Questions = new QuestionRepository(db);
            StudentExams = new StudentExamRepository(db);
            StudentExamAssignments = new StudentExamAssignmentRepository(db);
            Students = new GeneralRepository<Student>(db);
            Instructors = new GeneralRepository<Instructor>(db);
            Choices = new GeneralRepository<Choice>(db);
            ExamQuestions = new GeneralRepository<ExamQuestion>(db);
            StudentAnswers = new StudentAnswerRepository(db);
            Users = new UserRepository(db);
        }

        public async Task<int> SaveChangesAsync()
            => await _db.SaveChangesAsync();

        public void Dispose() => _db.Dispose();
    }
}