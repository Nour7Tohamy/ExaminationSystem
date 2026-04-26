using ExaminationSystem.Exceptions;
using ExaminationSystem.Helpers;
using Microsoft.AspNetCore.Authorization;

namespace ExaminationSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Instructor")]
    public class ExamsController : ControllerBase
    {
        private readonly IExamService _examService;
        public ExamsController(IExamService examService) => _examService = examService;

        [HttpGet("my")]
        public async Task<IActionResult> GetMyExams()
        {
            var instructorId = ClaimsHelper.GetProfileId(User);
            return Ok(await _examService.GetInstructorExams(instructorId));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetExamById(int id)
        {
            try
            {
                var instructorId = ClaimsHelper.GetProfileId(User);
                return Ok(await _examService.GetExamById(id, instructorId));
            }
            catch (NotFoundException ex) { return NotFound(new { message = ex.Message }); }
        }

        [HttpGet("{id}/details")]
        public async Task<IActionResult> GetExamDetails(int id)
        {
            try
            {
                var instructorId = ClaimsHelper.GetProfileId(User);
                return Ok(await _examService.GetExamDetails(id, instructorId));
            }
            catch (NotFoundException ex) { return NotFound(new { message = ex.Message }); }
            catch (ForbiddenException) { return Forbid(); }
        }

        [HttpGet("course/{courseId}")]
        public async Task<IActionResult> GetCourseExams(int courseId)
        {
            var instructorId = ClaimsHelper.GetProfileId(User);
            return Ok(await _examService.GetCourseExams(courseId, instructorId));
        }

        [HttpPost("manual")]
        public async Task<IActionResult> CreateManualExam([FromBody] CreateExamDto dto)
        {
            try
            {
                var instructorId = ClaimsHelper.GetProfileId(User);
                var created = await _examService.CreateManualExam(dto, instructorId);
                return CreatedAtAction(nameof(GetExamById), new { id = created.Id }, created);
            }
            catch (NotFoundException ex) { return NotFound(new { message = ex.Message }); }
            catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
        }

        [HttpPost("auto")]
        public async Task<IActionResult> CreateAutoExam([FromBody] AutoExamConfigDto dto)
        {
            try
            {
                var instructorId = ClaimsHelper.GetProfileId(User);
                var created = await _examService.CreateAutoExam(dto, instructorId);
                return CreatedAtAction(nameof(GetExamById), new { id = created.Id }, created);
            }
            catch (NotFoundException ex) { return NotFound(new { message = ex.Message }); }
            catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateExam(int id, [FromBody] UpdateExamDto dto)
        {
            if (id != dto.Id) return BadRequest(new { message = "Id mismatch." });
            try
            {
                var instructorId = ClaimsHelper.GetProfileId(User);
                return Ok(await _examService.UpdateExam(dto, instructorId));
            }
            catch (NotFoundException ex) { return NotFound(new { message = ex.Message }); }
            catch (ForbiddenException) { return Forbid(); }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteExam(int id)
        {
            try
            {
                var instructorId = ClaimsHelper.GetProfileId(User);
                await _examService.DeleteExam(id, instructorId);
                return NoContent();
            }
            catch (NotFoundException ex) { return NotFound(new { message = ex.Message }); }
            catch (ForbiddenException) { return Forbid(); }
        }

        [HttpPost("{examId}/questions")]
        public async Task<IActionResult> AssignQuestion(int examId, [FromBody] AssignQuestionToExamDto dto)
        {
            try
            {
                var instructorId = ClaimsHelper.GetProfileId(User);
                await _examService.AssignQuestionToExam(examId, dto.QuestionId, instructorId);
                return Ok(new { message = "Question assigned successfully." });
            }
            catch (NotFoundException ex) { return NotFound(new { message = ex.Message }); }
            catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
        }

        [HttpDelete("{examId}/questions/{questionId}")]
        public async Task<IActionResult> RemoveQuestion(int examId, int questionId)
        {
            try
            {
                var instructorId = ClaimsHelper.GetProfileId(User);
                await _examService.RemoveQuestionFromExam(examId, questionId, instructorId);
                return NoContent();
            }
            catch (NotFoundException ex) 
            { 
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpGet("{id}/results")]
        public async Task<IActionResult> GetExamResults(int id)
        {
            try
            {
                var instructorId = ClaimsHelper.GetProfileId(User);
                var results = await _examService.GetExamResults(id, instructorId);
                return Ok(results);
            }
            catch (NotFoundException ex) 
            { 
                return NotFound(new { message = ex.Message });
            }
        }
    }
}