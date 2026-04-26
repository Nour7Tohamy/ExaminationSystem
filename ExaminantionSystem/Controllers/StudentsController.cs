using ExaminationSystem.Exceptions;
using ExaminationSystem.Helpers;
using Microsoft.AspNetCore.Authorization;

namespace ExaminationSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _studentService;
        public StudentsController(IStudentService studentService) => _studentService = studentService;

        /// <summary>Student views their own profile</summary>
        [HttpGet("profile")]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> GetMyProfile()
        {
            try
            {
                var studentId = ClaimsHelper.GetProfileId(User);
                return Ok(await _studentService.GetStudentProfile(studentId));
            }
            catch (NotFoundException ex) { return NotFound(new { message = ex.Message }); }
        }

        /// <summary>Student views their enrolled courses</summary>
        [HttpGet("my-courses")]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> GetMyCourses()
        {
            var studentId = ClaimsHelper.GetProfileId(User);
            return Ok(await _studentService.GetStudentCourses(studentId));
        }

        /// <summary>Instructor views all students in a course</summary>
        [HttpGet("course/{courseId}")]
        [Authorize(Roles = "Instructor")]
        public async Task<IActionResult> GetCourseStudents(int courseId)
        {
            try
            {
                var instructorId = ClaimsHelper.GetProfileId(User);
                return Ok(await _studentService.GetCourseStudents(courseId, instructorId));
            }
            catch (NotFoundException ex) { return NotFound(new { message = ex.Message }); }
        }

        /// <summary>Instructor enrolls a student in a course</summary>
        [HttpPost("enroll")]
        [Authorize(Roles = "Instructor")]
        public async Task<IActionResult> EnrollStudent([FromBody] EnrollmentStudentDto dto)
        {
            try
            {
                var instructorId = ClaimsHelper.GetProfileId(User);
                await _studentService.EnrollStudent(dto.StudentId, dto.CourseId, instructorId);
                return Ok(new { message = "Student enrolled successfully." });
            }
            catch (NotFoundException ex) { return NotFound(new { message = ex.Message }); }
            catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
        }

        /// <summary>Instructor assigns an exam to a student (must be enrolled first)</summary>
        [HttpPost("assign-exam")]
        [Authorize(Roles = "Instructor")]
        public async Task<IActionResult> AssignExam([FromBody] StudentExamAssignmentDto dto)
        {
            try
            {
                var instructorId = ClaimsHelper.GetProfileId(User);
                await _studentService.AssignExamToStudent(dto.StudentId, dto.ExamId, instructorId);
                return Ok(new { message = "Exam assigned to student successfully." });
            }
            catch (NotFoundException ex) { return NotFound(new { message = ex.Message }); }
            catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
        }
    }
}