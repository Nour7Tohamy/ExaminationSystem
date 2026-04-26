using ExaminationSystem.Exceptions;
using ExaminationSystem.Helpers;
using Microsoft.AspNetCore.Authorization;

namespace ExaminationSystem.Controllers
{
    [Route("api/student-exams")]
    [ApiController]
    [Authorize(Roles = "Student")]
    public class StudentExamsController : ControllerBase
    {
        private readonly IStudentExamService _studentExamService;
        public StudentExamsController(IStudentExamService studentExamService)
            => _studentExamService = studentExamService;

        /// <summary>Get all exams assigned to the logged-in student</summary>
        [HttpGet("my")]
        public async Task<IActionResult> GetMyExams()
        {
            var studentId = ClaimsHelper.GetProfileId(User);
            return Ok(await _studentExamService.GetStudentExams(studentId));
        }

        /// <summary>Check if student can take a specific exam</summary>
        [HttpGet("{examId}/can-take")]
        public async Task<IActionResult> CanTakeExam(int examId)
        {
            var studentId = ClaimsHelper.GetProfileId(User);
            var canTake = await _studentExamService.CanStudentTakeExam(studentId, examId);
            return Ok(new { canTake });
        }

        /// <summary>Start an exam — returns all questions (choices shown without correct answer)</summary>
        [HttpPost("{examId}/start")]
        public async Task<IActionResult> StartExam(int examId)
        {
            try
            {
                var studentId = ClaimsHelper.GetProfileId(User);
                var result = await _studentExamService.StartExam(studentId, examId);
                return Ok(result);
            }
            catch (NotFoundException ex) { return NotFound(new { message = ex.Message }); }
            catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
            catch (ForbiddenException) { return Forbid(); }
        }

        /// <summary>Submit a single answer during the exam</summary>
        [HttpPost("submit-answer")]
        public async Task<IActionResult> SubmitAnswer([FromBody] SubmitAnswerDto dto)
        {
            try
            {
                var studentId = ClaimsHelper.GetProfileId(User);
                await _studentExamService.SubmitAnswer(dto, studentId);
                return Ok(new { message = "Answer saved." });
            }
            catch (NotFoundException ex) { return NotFound(new { message = ex.Message }); }
            catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
            catch (ForbiddenException) { return Forbid(); }
        }

        /// <summary>Complete/submit the exam and get the result immediately</summary>
        [HttpPost("{studentExamId}/complete")]
        public async Task<IActionResult> CompleteExam(int studentExamId)
        {
            try
            {
                var studentId = ClaimsHelper.GetProfileId(User);
                var result = await _studentExamService.CompleteExam(studentExamId, studentId);
                return Ok(result);
            }
            catch (NotFoundException ex) { return NotFound(new { message = ex.Message }); }
            catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
            catch (ForbiddenException) { return Forbid(); }
        }

        /// <summary>View result of a previously submitted exam</summary>
        [HttpGet("{studentExamId}/result")]
        public async Task<IActionResult> GetResult(int studentExamId)
        {
            try
            {
                var studentId = ClaimsHelper.GetProfileId(User);
                var result = await _studentExamService.GetExamResult(studentExamId, studentId);
                return Ok(result);
            }
            catch (NotFoundException ex) { return NotFound(new { message = ex.Message }); }
            catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
            catch (ForbiddenException) { return Forbid(); }
        }
    }
}