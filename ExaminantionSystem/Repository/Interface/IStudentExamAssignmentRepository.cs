namespace ExaminationSystem.Repository.Interface
{
    public interface IStudentExamAssignmentRepository : IGeneralRepository<StudentExamAssignment>
    {
        Task AssignExam(int studentId, int examId, int enrollmentId);
        Task<bool> IsAssigned(int studentId, int examId);
        Task<bool> HasTakenFinal(int studentId, int courseId);
        Task<StudentExamAssignment?> GetAssignment(int studentId, int examId);
        IQueryable<StudentExamAssignment> GetAssignmentsForStudent(int studentId);
    }
}