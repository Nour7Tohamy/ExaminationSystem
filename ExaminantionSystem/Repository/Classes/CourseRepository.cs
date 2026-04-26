namespace ExaminationSystem.Repository.Classes
{
    public class CourseRepository : GeneralRepository<Course>, ICourseRepository
    {
        private readonly DbSet<Enrollment> _enrollments;

        public CourseRepository(ApplicationDbContext db) : base(db)
        {
            _enrollments = db.Set<Enrollment>();
        }

        public IQueryable<Course> GetInstructorCourses(int instructorId)
            => _dbset.Where(c => c.InstructorId == instructorId && !c.IsDeleted);


        public IQueryable<Course> GetStudentCourses(int studentId)
            => _dbset.Where(c => c.Enrollments.Any(e => e.StudentId == studentId && !e.IsDeleted)
                                && !c.IsDeleted);

        public async Task EnrollStudent(int courseId, int studentId)
        {
            if (await IsStudentEnrolled(courseId, studentId)) return;

            var enrollment = new Enrollment
            {
                CourseId = courseId,
                StudentId = studentId,
                EnrollmentDate = DateTime.UtcNow
            };
            await _enrollments.AddAsync(enrollment);
        }

        public async Task<bool> IsStudentEnrolled(int courseId, int studentId)
            => await _enrollments.AnyAsync(e => e.CourseId == courseId && e.StudentId == studentId && !e.IsDeleted);

        public async Task<bool> CanStudentAccessCourse(int courseId, int studentId)
            => await IsStudentEnrolled(courseId, studentId);

        public async Task<bool> IsCourseOwnedByInstructor(int courseId, int instructorId)
            => await _dbset.AnyAsync(c => c.Id == courseId && c.InstructorId == instructorId && !c.IsDeleted);

        public IQueryable<Enrollment> GetCourseEnrollments(int courseId)
            => _enrollments.Include(e => e.Student)
                           .Where(e => e.CourseId == courseId && !e.IsDeleted);
    }
}
