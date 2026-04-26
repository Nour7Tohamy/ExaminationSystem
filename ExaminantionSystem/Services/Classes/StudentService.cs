using ExaminationSystem.Exceptions;

namespace ExaminationSystem.Services.Classes
{
    public class StudentService : IStudentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public StudentService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<StudentProfileDto> GetStudentProfile(int studentId)
        {
            var student = await _unitOfWork.Students.GetAll()
                .Include(s => s.User)
                .Include(s => s.Enrollments)
                .Include(s => s.StudentExamAssignments)
                .FirstOrDefaultAsync(s => s.Id == studentId);

            if (student == null)
                throw new NotFoundException("Student not found.");

            return _mapper.Map<StudentProfileDto>(student);
        }

        public async Task<IEnumerable<StudentCourseDto>> GetStudentCourses(int studentId)
        {
            var enrollments = await _unitOfWork.Courses.GetCourseEnrollments(0)
                .Where(e => e.StudentId == studentId)
                .Include(e => e.Course).ThenInclude(c => c.Instructor)
                .ToListAsync();

            // Use a direct query for better performance
            var result = await _unitOfWork.Students.GetAll()
                .Where(s => s.Id == studentId)
                .SelectMany(s => s.Enrollments)
                .Include(e => e.Course).ThenInclude(c => c.Instructor)
                .ToListAsync();

            return _mapper.Map<IEnumerable<StudentCourseDto>>(result);
        }

        public async Task<IEnumerable<StudentDto>> GetCourseStudents(int courseId, int instructorId)
        {
            var course = await _unitOfWork.Courses.GetAll()
                .FirstOrDefaultAsync(c => c.Id == courseId && c.InstructorId == instructorId);
            if (course == null)
                throw new NotFoundException("Course not found or not yours.");

            var students = await _unitOfWork.Courses.GetCourseEnrollments(courseId)
                .Select(e => e.Student)
                .Include(s => s.User)
                .ToListAsync();

            return _mapper.Map<IEnumerable<StudentDto>>(students);
        }

        public async Task EnrollStudent(int studentId, int courseId, int instructorId)
        {
            var course = await _unitOfWork.Courses.GetAll()
                .FirstOrDefaultAsync(c => c.Id == courseId && c.InstructorId == instructorId);
            if (course == null)
                throw new NotFoundException("Course not found or not yours.");

            var student = await _unitOfWork.Students.GetByIdAsNoTracking(studentId);
            if (student == null)
                throw new NotFoundException("Student not found.");

            if (await _unitOfWork.Courses.IsStudentEnrolled(courseId, studentId))
                throw new InvalidOperationException("Student is already enrolled in this course.");

            await _unitOfWork.Courses.EnrollStudent(courseId, studentId);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<bool> IsStudentEnrolled(int studentId, int courseId)
            => await _unitOfWork.Courses.IsStudentEnrolled(courseId, studentId);

        public async Task AssignExamToStudent(int studentId, int examId, int instructorId)
        {
            var exam = await _unitOfWork.Exams.GetAll()
                .FirstOrDefaultAsync(e => e.Id == examId && e.InstructorId == instructorId);
            if (exam == null)
                throw new NotFoundException("Exam not found or not yours.");

            var enrollment = await _unitOfWork.Courses.GetCourseEnrollments(exam.CourseId)
                .FirstOrDefaultAsync(e => e.StudentId == studentId);
            if (enrollment == null)
                throw new InvalidOperationException("Student must be enrolled in the course before being assigned an exam.");

            if (await _unitOfWork.StudentExamAssignments.IsAssigned(studentId, examId))
                throw new InvalidOperationException("Student is already assigned to this exam.");

            // For Final exams: check student hasn't already taken a final in this course
            if (exam.ExamType == ExamType.Final)
            {
                var hasFinal = await _unitOfWork.StudentExamAssignments.HasTakenFinal(studentId, exam.CourseId);
                if (hasFinal)
                    throw new InvalidOperationException("Student has already taken a final exam in this course.");
            }

            await _unitOfWork.StudentExamAssignments.AssignExam(studentId, examId, enrollment.Id);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<bool> IsExamAssigned(int studentId, int examId)
            => await _unitOfWork.StudentExamAssignments.IsAssigned(studentId, examId);
    }
}