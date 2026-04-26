using ExaminationSystem.Exceptions;
using ExaminationSystem.Helpers;
using Microsoft.AspNetCore.Authorization;

namespace ExaminationSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CoursesController : ControllerBase
    {
        private readonly ICourseService _courseService;
        public CoursesController(ICourseService courseService)
        {
            _courseService = courseService;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCourseById(int id)
        {
            try { return Ok(await _courseService.GetCourseById(id)); }
            catch (NotFoundException ex) { return NotFound(new { message = ex.Message }); }
        }

        [HttpGet("{id}/details")]
        [Authorize(Roles = "Instructor")]
        public async Task<IActionResult> GetCourseDetails(int id)
        {
            try { return Ok(await _courseService.GetCourseDetails(id)); }
            catch (NotFoundException ex) { return NotFound(new { message = ex.Message }); }
        }

        [HttpGet("my")]
        [Authorize(Roles = "Instructor")]
        public async Task<IActionResult> GetMyCourses()
        {
            var instructorId = ClaimsHelper.GetProfileId(User);
            return Ok(await _courseService.GetInstructorCourses(instructorId));
        }

        [HttpPost]
        [Authorize(Roles = "Instructor")]
        public async Task<IActionResult> CreateCourse([FromBody] CreateCourseDto dto)
        {
            try
            {
                var instructorId = ClaimsHelper.GetProfileId(User);
                var created = await _courseService.CreateCourse(dto, instructorId);
                return CreatedAtAction(nameof(GetCourseById), new { id = created.Id }, created);
            }
            catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Instructor")]
        public async Task<IActionResult> UpdateCourse(int id, [FromBody] UpdateCourseDto dto)
        {
            if (id != dto.Id) return BadRequest(new { message = "Id mismatch." });
            try
            {
                var instructorId = ClaimsHelper.GetProfileId(User);
                return Ok(await _courseService.UpdateCourse(dto, instructorId));
            }
            catch (NotFoundException ex) { return NotFound(new { message = ex.Message }); }
            catch (ForbiddenException) { return Forbid(); }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Instructor")]
        public async Task<IActionResult> DeleteCourse(int id)
        {
            try
            {
                var instructorId = ClaimsHelper.GetProfileId(User);
                await _courseService.DeleteCourse(id, instructorId);
                return NoContent();
            }
            catch (NotFoundException ex) { return NotFound(new { message = ex.Message }); }
            catch (ForbiddenException) { return Forbid(); }
        }
    }
}