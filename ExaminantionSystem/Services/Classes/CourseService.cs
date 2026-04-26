using ExaminationSystem.Exceptions;

namespace ExaminationSystem.Services.Classes
{
    public class CourseService : ICourseService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CourseService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CourseDto> GetCourseById(int id)
        {
            var course = await _unitOfWork.Courses.GetAll()
                .Include(c => c.Instructor)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (course == null)
                throw new NotFoundException("Course not found.");

            return _mapper.Map<CourseDto>(course);
        }

        public async Task<CourseDetailsDto> GetCourseDetails(int id)
        {
            var course = await _unitOfWork.Courses.GetAll()
                .Include(c => c.Exams)
                .Include(c => c.Instructor)
                .Include(c => c.Enrollments)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (course == null)
                throw new NotFoundException("Course not found.");

            return new CourseDetailsDto
            {
                Id = course.Id,
                Name = course.Name,
                CourseCode = course.CourseCode,
                Description = course.Description,
                CreditHours = course.CreditHours,
                InstructorName = course.Instructor?.Name ?? "Unknown",
                TotalExams = course.Exams.Count,
                TotalStudents = course.Enrollments.Count,
                CreatedAt = course.CreatedAt
            };
        }

        public async Task<IEnumerable<CourseDto>> GetInstructorCourses(int instructorId)
        {
            var courses = await _unitOfWork.Courses.GetAll()
                .Where(c => c.InstructorId == instructorId)
                .Include(c => c.Instructor)
                .ToListAsync();

            return courses.Select(c => _mapper.Map<CourseDto>(c));
        }

        public async Task<CourseDto> CreateCourse(CreateCourseDto dto, int instructorId)
        {
            if (await _unitOfWork.Courses.GetAll().AnyAsync(c => c.CourseCode == dto.CourseCode && c.InstructorId == instructorId))
                throw new InvalidOperationException("A course with the same code already exists for this instructor.");

            var course = _mapper.Map<Course>(dto);
            course.InstructorId = instructorId;

            _unitOfWork.Courses.Add(course);
            await _unitOfWork.SaveChangesAsync();

            var createdCourse = await _unitOfWork.Courses.GetAll()
                .Include(c => c.Instructor)
                .FirstAsync(c => c.Id == course.Id);

            return _mapper.Map<CourseDto>(createdCourse);
        }

        public async Task<CourseDto> UpdateCourse(UpdateCourseDto dto, int instructorId)
        {
            var course = await _unitOfWork.Courses.GetAll()
                .Include(c => c.Instructor)
                .FirstOrDefaultAsync(c => c.Id == dto.Id);

            if (course == null)
                throw new NotFoundException("Course not found.");

            if (course.InstructorId != instructorId)
                throw new ForbiddenException("You cannot edit this course.");

            _mapper.Map(dto, course);
            _unitOfWork.Courses.Update(course);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<CourseDto>(course);
        }

        public async Task<bool> DeleteCourse(int id, int instructorId)
        {
            var course = await _unitOfWork.Courses.GetByIdAsTracking(id);

            if (course == null)
                throw new NotFoundException("Course not found.");

            if (course.InstructorId != instructorId)
                throw new ForbiddenException("You cannot delete this course.");

            _unitOfWork.Courses.SoftDelete(course);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }
    }
}