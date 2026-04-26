using ExaminationSystem.DTOs.EnrollmentDTOs;
using ExaminationSystem.DTOs.StudentDTOs;

namespace ExaminationSystem.Services.Interfaces
{
    public interface IStudentService
    {
 
        // Student Info
         Task<StudentProfileDto> GetStudentProfile(int studentId);
        Task<IEnumerable<StudentCourseDto>> GetStudentCourses(int studentId);
        Task<IEnumerable<StudentDto>> GetCourseStudents(int courseId, int instructorId);

 
        // Enrollment (Instructor assigns student to course first)
         Task EnrollStudent(int studentId, int courseId, int instructorId);
        Task<bool> IsStudentEnrolled(int studentId, int courseId);

 
        // Exam Assignment (Instructor assigns exam to student after enrollment)
         Task AssignExamToStudent(int studentId, int examId, int instructorId);
        Task<bool> IsExamAssigned(int studentId, int examId);
    }
}