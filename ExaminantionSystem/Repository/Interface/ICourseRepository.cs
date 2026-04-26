namespace ExaminationSystem.Repository.Interface
{
    public interface ICourseRepository : IGeneralRepository<Course>
    {
        IQueryable<Course> GetInstructorCourses(int instructorId);
        IQueryable<Course> GetStudentCourses(int studentId);
        Task EnrollStudent(int courseId, int studentId);
        Task<bool> IsStudentEnrolled(int courseId, int studentId);
        Task<bool> CanStudentAccessCourse(int courseId, int studentId);
        Task<bool> IsCourseOwnedByInstructor(int courseId, int instructorId);
        IQueryable<Enrollment> GetCourseEnrollments(int courseId);
    }
}
