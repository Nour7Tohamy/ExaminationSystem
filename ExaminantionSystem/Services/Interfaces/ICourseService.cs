namespace ExaminationSystem.Services.Interfaces
{
    public interface ICourseService 
    {
        Task<CourseDto> GetCourseById(int id);
        Task<CourseDetailsDto> GetCourseDetails(int id);
        Task<IEnumerable<CourseDto>> GetInstructorCourses(int instructorId);
        Task<CourseDto> CreateCourse(CreateCourseDto dto, int instructorId);
        Task<CourseDto> UpdateCourse(UpdateCourseDto dto, int instructorId);
        Task<bool> DeleteCourse(int id, int instructorId);
    }
}
    