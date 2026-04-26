using ExaminationSystem.Exceptions;
using ExaminationSystem.Helpers;
using Microsoft.AspNetCore.Authorization;

namespace ExaminationSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Instructor")]
    public class QuestionsController : ControllerBase
    {
        private readonly IQuestionService _questionService;
        public QuestionsController(IQuestionService questionService) => _questionService = questionService;

        [HttpGet("my")]
        public async Task<IActionResult> GetMyQuestions()
        {
            var instructorId = ClaimsHelper.GetProfileId(User);
            return Ok(await _questionService.GetInstructorQuestions(instructorId));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetQuestion(int id)
        {
            try
            {
                var instructorId = ClaimsHelper.GetProfileId(User);
                return Ok(await _questionService.GetQuestionById(id, instructorId));
            }
            catch (NotFoundException ex) { return NotFound(new { message = ex.Message }); }
        }

        [HttpGet("exam/{examId}")]
        public async Task<IActionResult> GetExamQuestions(int examId)
        {
            try
            {
                var instructorId = ClaimsHelper.GetProfileId(User);
                return Ok(await _questionService.GetExamQuestions(examId, instructorId));
            }
            catch (NotFoundException ex) { return NotFound(new { message = ex.Message }); }
        }

        [HttpPost]
        public async Task<IActionResult> CreateQuestion([FromBody] CreateQuestionDto dto)
        {
            try
            {
                var instructorId = ClaimsHelper.GetProfileId(User);
                var created = await _questionService.CreateQuestion(dto, instructorId);
                return CreatedAtAction(nameof(GetQuestion), new { id = created.Id }, created);
            }
            catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateQuestion(int id, [FromBody] UpdateQuestionDto dto)
        {
            if (id != dto.Id) return BadRequest(new { message = "Id mismatch." });
            try
            {
                var instructorId = ClaimsHelper.GetProfileId(User);
                return Ok(await _questionService.UpdateQuestion(dto, instructorId));
            }
            catch (NotFoundException ex) { return NotFound(new { message = ex.Message }); }
            catch (ForbiddenException) { return Forbid(); }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteQuestion(int id)
        {
            try
            {
                var instructorId = ClaimsHelper.GetProfileId(User);
                await _questionService.DeleteQuestion(id, instructorId);
                return NoContent();
            }
            catch (NotFoundException ex) { return NotFound(new { message = ex.Message }); }
            catch (ForbiddenException) { return Forbid(); }
        }

        // ── Choices ──────────────────────────────────────────────
        [HttpPost("choices")]
        public async Task<IActionResult> AddChoice([FromBody] CreateChoiceDto dto)
        {
            try
            {
                var instructorId = ClaimsHelper.GetProfileId(User);
                return Ok(await _questionService.AddChoice(dto, instructorId));
            }
            catch (NotFoundException ex) { return NotFound(new { message = ex.Message }); }
        }

        [HttpPut("choices/{id}")]
        public async Task<IActionResult> UpdateChoice(int id, [FromBody] UpdateChoiceDto dto)
        {
            if (id != dto.Id) return BadRequest(new { message = "Id mismatch." });
            try
            {
                var instructorId = ClaimsHelper.GetProfileId(User);
                return Ok(await _questionService.UpdateChoice(dto, instructorId));
            }
            catch (NotFoundException ex) { return NotFound(new { message = ex.Message }); }
            catch (ForbiddenException) { return Forbid(); }
        }

        [HttpDelete("choices/{id}")]
        public async Task<IActionResult> DeleteChoice(int id)
        {
            try
            {
                var instructorId = ClaimsHelper.GetProfileId(User);
                await _questionService.DeleteChoice(id, instructorId);
                return NoContent();
            }
            catch (NotFoundException ex) { return NotFound(new { message = ex.Message }); }
            catch (ForbiddenException) { return Forbid(); }
        }
    }
}