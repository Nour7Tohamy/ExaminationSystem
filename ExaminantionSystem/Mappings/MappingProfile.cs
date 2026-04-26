namespace ExaminationSystem.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // ========================
            // Choice Mappings
            // ========================
            CreateMap<Choice, ChoiceDto>();
            CreateMap<Choice, ChoiceWithAnswerDto>();
            CreateMap<CreateChoiceDto, Choice>();
            CreateMap<UpdateChoiceDto, Choice>()
                .ForMember(dest => dest.Id, opt => opt.Ignore());

            // ========================
            // Question Mappings
            // ========================
            CreateMap<Question, QuestionDto>()
                .ForMember(dest => dest.Level, opt => opt.MapFrom(src => src.Level.ToString()))
                .ForMember(dest => dest.Choices, opt => opt.MapFrom(src => src.Choices));

            CreateMap<Question, QuestionWithAnswerDto>()
                .ForMember(dest => dest.Level, opt => opt.MapFrom(src => src.Level.ToString()))
                .ForMember(dest => dest.Choices, opt => opt.MapFrom(src => src.Choices));

            CreateMap<CreateQuestionDto, Question>()
                .ForMember(dest => dest.Level, opt => opt.MapFrom(src => (QuestionLevel)src.Level))
                .ForMember(dest => dest.Choices, opt => opt.MapFrom(src => src.Choices));

            CreateMap<UpdateQuestionDto, Question>()
                .ForMember(dest => dest.Level, opt => opt.MapFrom(src => (QuestionLevel)src.Level))
                .ForMember(dest => dest.Id, opt => opt.Ignore());

            // ========================
            // Course Mappings
            // ========================
            CreateMap<Course, CourseDto>()
                .ForMember(dest => dest.InstructorName, opt => opt.MapFrom(src => src.Instructor.Name));

            CreateMap<Course, CourseDetailsDto>()
                .ForMember(dest => dest.InstructorName, opt => opt.MapFrom(src => src.Instructor.Name))
                .ForMember(dest => dest.TotalExams, opt => opt.MapFrom(src => src.Exams.Count))
                .ForMember(dest => dest.TotalStudents, opt => opt.MapFrom(src => src.Enrollments.Count));

            CreateMap<CreateCourseDto, Course>();
            CreateMap<UpdateCourseDto, Course>()
                .ForMember(dest => dest.Id, opt => opt.Ignore());

            // ========================
            // Exam Mappings
            // ========================
            CreateMap<Exam, ExamDto>()
                .ForMember(dest => dest.ExamType, opt => opt.MapFrom(src => src.ExamType.ToString()))
                .ForMember(dest => dest.CourseName, opt => opt.MapFrom(src => src.Course != null ? src.Course.Name : null))
                .ForMember(dest => dest.InstructorName, opt => opt.MapFrom(src => src.Instructor != null ? src.Instructor.Name : null));

            CreateMap<Exam, ExamDetailsDto>()
                .ForMember(dest => dest.ExamType, opt => opt.MapFrom(src => src.ExamType.ToString()))
                .ForMember(dest => dest.CourseName, opt => opt.MapFrom(src => src.Course != null ? src.Course.Name : null))
                .ForMember(dest => dest.InstructorName, opt => opt.MapFrom(src => src.Instructor != null ? src.Instructor.Name : null))
                .ForMember(dest => dest.Questions, opt => opt.MapFrom(src =>
                    src.ExamQuestions.Select(eq => eq.Question)));

            CreateMap<CreateExamDto, Exam>()
                .ForMember(dest => dest.ExamType, opt => opt.MapFrom(src => (ExamType)src.ExamType));

            CreateMap<UpdateExamDto, Exam>()
                .ForMember(dest => dest.Id, opt => opt.Ignore());

            // ========================
            // Instructor Mappings
            // ========================
            CreateMap<Instructor, InstructorDto>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.User != null ? src.User.Email : null));

            CreateMap<Instructor, InstructorProfileDto>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.User != null ? src.User.Email : null))
                .ForMember(dest => dest.TotalCourses, opt => opt.MapFrom(src => src.Courses != null ? src.Courses.Count : 0))
                .ForMember(dest => dest.TotalQuestions, opt => opt.MapFrom(src => src.Questions != null ? src.Questions.Count : 0));

            // ========================
            // Enrollment Mappings
            // ========================
            CreateMap<Enrollment, EnrollmentDto>()
                .ForMember(dest => dest.StudentName, opt => opt.MapFrom(src => src.Student != null ? src.Student.Name : null))
                .ForMember(dest => dest.CourseName, opt => opt.MapFrom(src => src.Course != null ? src.Course.Name : null));

            CreateMap<Enrollment, StudentCourseDto>()
                .ForMember(dest => dest.CourseId, opt => opt.MapFrom(src => src.CourseId))
                .ForMember(dest => dest.CourseName, opt => opt.MapFrom(src => src.Course != null ? src.Course.Name : null))
                .ForMember(dest => dest.CourseCode, opt => opt.MapFrom(src => src.Course != null ? src.Course.CourseCode : null))
                .ForMember(dest => dest.InstructorName, opt => opt.MapFrom(src =>
                    src.Course != null && src.Course.Instructor != null ? src.Course.Instructor.Name : null));

            // ========================
            // Student Mappings
            // ========================
            CreateMap<Student, StudentDto>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.User != null ? src.User.Email : null));

            CreateMap<Student, StudentProfileDto>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.User != null ? src.User.Email : null))
                .ForMember(dest => dest.TotalEnrollments, opt => opt.MapFrom(src => src.Enrollments != null ? src.Enrollments.Count : 0))
                .ForMember(dest => dest.TotalExamsTaken, opt => opt.MapFrom(src =>
                    src.StudentExamAssignments != null ? src.StudentExamAssignments.Count(a => a.IsTaken) : 0));

            // ========================
            // StudentExam Mappings
            // ========================
            CreateMap<StudentExam, StudentExamListDto>()
                .ForMember(dest => dest.ExamId, opt => opt.MapFrom(src =>
                    src.studentExamAssignment != null ? src.studentExamAssignment.ExamId : 0))
                .ForMember(dest => dest.ExamName, opt => opt.MapFrom(src =>
                    src.studentExamAssignment != null && src.studentExamAssignment.Exam != null
                    ? src.studentExamAssignment.Exam.Name : null))
                .ForMember(dest => dest.ExamType, opt => opt.MapFrom(src =>
                    src.studentExamAssignment != null && src.studentExamAssignment.Exam != null
                    ? src.studentExamAssignment.Exam.ExamType.ToString() : null))
                .ForMember(dest => dest.CourseName, opt => opt.MapFrom(src =>
                    src.studentExamAssignment != null && src.studentExamAssignment.Exam != null
                    && src.studentExamAssignment.Exam.Course != null
                    ? src.studentExamAssignment.Exam.Course.Name : null));

            // ExamQuestion -> ExamQuestionDto
            CreateMap<ExamQuestion, ExamQuestionDto>()
                .ForMember(dest => dest.QuestionId, opt => opt.MapFrom(src => src.QuestionId))
                .ForMember(dest => dest.QuestionText, opt => opt.MapFrom(src => src.Question != null ? src.Question.QuestionText : null))
                .ForMember(dest => dest.Level, opt => opt.MapFrom(src => src.Question != null ? src.Question.Level.ToString() : null))
                .ForMember(dest => dest.Choices, opt => opt.MapFrom(src => src.Question != null ? src.Question.Choices : null));
        }
    }
}