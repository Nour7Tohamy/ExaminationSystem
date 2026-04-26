using ExaminationSystem.Data;
using ExaminationSystem.Models.Enums;
using ExaminationSystem.Models.MainModels;
using ExaminationSystem.Models.SubModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ExaminationSystem.FakeData
{
    public static class SeedData
    {
        public static async Task Initialize(IServiceProvider serviceProvider)
        {
            using var context = new ApplicationDbContext(
                serviceProvider.GetRequiredService<DbContextOptions<ApplicationDbContext>>());

            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            // Create Roles
            await CreateRoles(roleManager);

            // Create Users (Instructors & Students)
            var (instructorUsers, studentUsers) = await CreateUsers(userManager);

            // Save to get IDs
            await context.SaveChangesAsync();

            // Create Instructors
            var instructors = await CreateInstructors(context, instructorUsers);

            // Create Students
            var students = await CreateStudents(context, studentUsers);

            // Create Courses
            var courses = await CreateCourses(context, instructors);

            // Create Questions with Choices
            var questions = await CreateQuestionsWithChoices(context, instructors);

            // Create Exams
            var exams = await CreateExams(context, courses, instructors);

            // Assign Questions to Exams
            await AssignQuestionsToExams(context, exams, questions);

            // Enroll Students in Courses
            await EnrollStudents(context, students, courses);

            // Assign Exams to Students
            await AssignExamsToStudents(context, students, exams, context.Enrollments.ToList());

            await context.SaveChangesAsync();

            Console.WriteLine("✅ Seed Data Added Successfully!");
        }

        private static async Task CreateRoles(RoleManager<IdentityRole> roleManager)
        {
            string[] roles = { "Instructor", "Student", "Admin" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }
        }

        private static async Task<(List<ApplicationUser>, List<ApplicationUser>)> CreateUsers(
            UserManager<ApplicationUser> userManager)
        {
            var instructorUsers = new List<ApplicationUser>();
            var studentUsers = new List<ApplicationUser>();

            // Create Instructors
            var instructorData = new[]
            {
                new { Email = "ahmed.instructor@exam.com", UserName = "ahmed.instructor", Name = "Dr. Ahmed Hassan" },
                new { Email = "fatma.instructor@exam.com", UserName = "fatma.instructor", Name = "Dr. Fatma Ali" },
                new { Email = "mohamed.instructor@exam.com", UserName = "mohamed.instructor", Name = "Dr. Mohamed Salem" }
            };

            foreach (var data in instructorData)
            {
                var user = await userManager.FindByEmailAsync(data.Email);
                if (user == null)
                {
                    user = new ApplicationUser
                    {
                        UserName = data.UserName,
                        Email = data.Email,
                        EmailConfirmed = true
                    };
                    await userManager.CreateAsync(user, "Instructor@123");
                    await userManager.AddToRoleAsync(user, "Instructor");
                }
                instructorUsers.Add(user);
            }

            // Create Students
            var studentData = new[]
            {
                new { Email = "ali.student@exam.com", UserName = "ali.student", Name = "Ali Mohamed" },
                new { Email = "sara.student@exam.com", UserName = "sara.student", Name = "Sara Ahmed" },
                new { Email = "omar.student@exam.com", UserName = "omar.student", Name = "Omar Khaled" },
                new { Email = "nour.student@exam.com", UserName = "nour.student", Name = "Nour Hassan" },
                new { Email = "mona.student@exam.com", UserName = "mona.student", Name = "Mona Samir" }
            };

            foreach (var data in studentData)
            {
                var user = await userManager.FindByEmailAsync(data.Email);
                if (user == null)
                {
                    user = new ApplicationUser
                    {
                        UserName = data.UserName,
                        Email = data.Email,
                        EmailConfirmed = true
                    };
                    await userManager.CreateAsync(user, "Student@123");
                    await userManager.AddToRoleAsync(user, "Student");
                }
                studentUsers.Add(user);
            }

            return (instructorUsers, studentUsers);
        }

        private static async Task<List<Instructor>> CreateInstructors(
            ApplicationDbContext context, List<ApplicationUser> instructorUsers)
        {
            var instructors = new List<Instructor>();

            if (!context.Instructors.Any())
            {
                var instructorData = new[]
                {
                    new { UserId = instructorUsers[0].Id, Name = "Dr. Ahmed Hassan", Specialization = "Computer Science" },
                    new { UserId = instructorUsers[1].Id, Name = "Dr. Fatma Ali", Specialization = "Mathematics" },
                    new { UserId = instructorUsers[2].Id, Name = "Dr. Mohamed Salem", Specialization = "Software Engineering" }
                };

                foreach (var data in instructorData)
                {
                    var instructor = new Instructor
                    {
                        UserId = data.UserId,
                        Name = data.Name,
                        Specialization = data.Specialization
                    };
                    context.Instructors.Add(instructor);
                    instructors.Add(instructor);
                }

                await context.SaveChangesAsync();
            }
            else
            {
                instructors = await context.Instructors.ToListAsync();
            }

            return instructors;
        }

        private static async Task<List<Student>> CreateStudents(
            ApplicationDbContext context, List<ApplicationUser> studentUsers)
        {
            var students = new List<Student>();

            if (!context.Students.Any())
            {
                var studentData = new[]
                {
                    new { UserId = studentUsers[0].Id, Name = "Ali Mohamed", DOB = new DateTime(2002, 5, 15) },
                    new { UserId = studentUsers[1].Id, Name = "Sara Ahmed", DOB = new DateTime(2003, 3, 22) },
                    new { UserId = studentUsers[2].Id, Name = "Omar Khaled", DOB = new DateTime(2002, 8, 10) },
                    new { UserId = studentUsers[3].Id, Name = "Nour Hassan", DOB = new DateTime(2003, 1, 5) },
                    new { UserId = studentUsers[4].Id, Name = "Mona Samir", DOB = new DateTime(2002, 11, 30) }
                };

                foreach (var data in studentData)
                {
                    var student = new Student
                    {
                        UserId = data.UserId,
                        Name = data.Name,
                        DateOfBirth = data.DOB
                    };
                    context.Students.Add(student);
                    students.Add(student);
                }

                await context.SaveChangesAsync();
            }
            else
            {
                students = await context.Students.ToListAsync();
            }

            return students;
        }

        private static async Task<List<Course>> CreateCourses(
            ApplicationDbContext context, List<Instructor> instructors)
        {
            var courses = new List<Course>();

            if (!context.Courses.Any())
            {
                var courseData = new[]
                {
                    new { Code = "CS101", Name = "Introduction to Programming", Desc = "Learn C# basics", Hours = 3, InstructorId = instructors[0].Id },
                    new { Code = "CS201", Name = "Data Structures", Desc = "Arrays, Lists, Trees", Hours = 4, InstructorId = instructors[0].Id },
                    new { Code = "CS301", Name = "Database Systems", Desc = "SQL and EF Core", Hours = 3, InstructorId = instructors[2].Id },
                    new { Code = "MATH101", Name = "Calculus I", Desc = "Limits and Derivatives", Hours = 3, InstructorId = instructors[1].Id },
                    new { Code = "CS401", Name = "Web Development", Desc = "ASP.NET Core", Hours = 4, InstructorId = instructors[2].Id }
                };

                foreach (var data in courseData)
                {
                    var course = new Course
                    {
                        CourseCode = data.Code,
                        Name = data.Name,
                        Description = data.Desc,
                        CreditHours = data.Hours,
                        InstructorId = data.InstructorId
                    };
                    context.Courses.Add(course);
                    courses.Add(course);
                }

                await context.SaveChangesAsync();
            }
            else
            {
                courses = await context.Courses.ToListAsync();
            }

            return courses;
        }

        private static async Task<List<Question>> CreateQuestionsWithChoices(
            ApplicationDbContext context, List<Instructor> instructors)
        {
            var questions = new List<Question>();

            if (!context.Questions.Any())
            {
                // Question 1 - Simple
                var q1 = new Question
                {
                    QuestionText = "What is C#?",
                    Level = QuestionLevel.Simple,
                    InstructorId = instructors[0].Id,
                    Name = "Q1"
                };
                context.Questions.Add(q1);
                questions.Add(q1);

                // Question 2 - Simple
                var q2 = new Question
                {
                    QuestionText = "What does OOP stand for?",
                    Level = QuestionLevel.Simple,
                    InstructorId = instructors[0].Id,
                    Name = "Q2"
                };
                context.Questions.Add(q2);
                questions.Add(q2);

                // Question 3 - Medium
                var q3 = new Question
                {
                    QuestionText = "What is the difference between abstract class and interface?",
                    Level = QuestionLevel.Medium,
                    InstructorId = instructors[0].Id,
                    Name = "Q3"
                };
                context.Questions.Add(q3);
                questions.Add(q3);

                // Question 4 - Medium
                var q4 = new Question
                {
                    QuestionText = "What is dependency injection?",
                    Level = QuestionLevel.Medium,
                    InstructorId = instructors[2].Id,
                    Name = "Q4"
                };
                context.Questions.Add(q4);
                questions.Add(q4);

                // Question 5 - Hard
                var q5 = new Question
                {
                    QuestionText = "Explain async/await in C#",
                    Level = QuestionLevel.Hard,
                    InstructorId = instructors[0].Id,
                    Name = "Q5"
                };
                context.Questions.Add(q5);
                questions.Add(q5);

                // Question 6 - Hard
                var q6 = new Question
                {
                    QuestionText = "What is the purpose of IQueryable vs IEnumerable?",
                    Level = QuestionLevel.Hard,
                    InstructorId = instructors[2].Id,
                    Name = "Q6"
                };
                context.Questions.Add(q6);
                questions.Add(q6);

                // Question 7 - Simple (Math)
                var q7 = new Question
                {
                    QuestionText = "What is the derivative of x^2?",
                    Level = QuestionLevel.Simple,
                    InstructorId = instructors[1].Id,
                    Name = "Q7"
                };
                context.Questions.Add(q7);
                questions.Add(q7);

                // Question 8 - Medium (Math)
                var q8 = new Question
                {
                    QuestionText = "What is the integral of 2x?",
                    Level = QuestionLevel.Medium,
                    InstructorId = instructors[1].Id,
                    Name = "Q8"
                };
                context.Questions.Add(q8);
                questions.Add(q8);

                await context.SaveChangesAsync();

                // Add Choices for each question
                await AddChoices(context, questions);
            }
            else
            {
                questions = await context.Questions.Include(q => q.Choices).ToListAsync();
            }

            return questions;
        }

        private static async Task AddChoices(ApplicationDbContext context, List<Question> questions)
        {
            // Choices for Q1
            context.Choices.AddRange(
                new Choice { QuestionId = questions[0].Id, ChoiceText = "A programming language", IsCorrect = true, Name = "C1" },
                new Choice { QuestionId = questions[0].Id, ChoiceText = "A database", IsCorrect = false, Name = "C2" },
                new Choice { QuestionId = questions[0].Id, ChoiceText = "An operating system", IsCorrect = false, Name = "C3" },
                new Choice { QuestionId = questions[0].Id, ChoiceText = "A web browser", IsCorrect = false, Name = "C4" }
            );

            // Choices for Q2
            context.Choices.AddRange(
                new Choice { QuestionId = questions[1].Id, ChoiceText = "Object Oriented Programming", IsCorrect = true, Name = "C5" },
                new Choice { QuestionId = questions[1].Id, ChoiceText = "Only One Programming", IsCorrect = false, Name = "C6" },
                new Choice { QuestionId = questions[1].Id, ChoiceText = "Oriented Object Programming", IsCorrect = false, Name = "C7" },
                new Choice { QuestionId = questions[1].Id, ChoiceText = "Original Object Programming", IsCorrect = false, Name = "C8" }
            );

            // Choices for Q3
            context.Choices.AddRange(
                new Choice { QuestionId = questions[2].Id, ChoiceText = "Abstract class can have implementation", IsCorrect = true, Name = "C9" },
                new Choice { QuestionId = questions[2].Id, ChoiceText = "Interface can have fields", IsCorrect = false, Name = "C10" },
                new Choice { QuestionId = questions[2].Id, ChoiceText = "No difference", IsCorrect = false, Name = "C11" },
                new Choice { QuestionId = questions[2].Id, ChoiceText = "Interface is faster", IsCorrect = false, Name = "C12" }
            );

            // Choices for Q4
            context.Choices.AddRange(
                new Choice { QuestionId = questions[3].Id, ChoiceText = "A design pattern for loose coupling", IsCorrect = true, Name = "C13" },
                new Choice { QuestionId = questions[3].Id, ChoiceText = "A way to inject SQL", IsCorrect = false, Name = "C14" },
                new Choice { QuestionId = questions[3].Id, ChoiceText = "A type of loop", IsCorrect = false, Name = "C15" },
                new Choice { QuestionId = questions[3].Id, ChoiceText = "A database operation", IsCorrect = false, Name = "C16" }
            );

            // Choices for Q5
            context.Choices.AddRange(
                new Choice { QuestionId = questions[4].Id, ChoiceText = "Asynchronous programming pattern", IsCorrect = true, Name = "C17" },
                new Choice { QuestionId = questions[4].Id, ChoiceText = "A synchronous method", IsCorrect = false, Name = "C18" },
                new Choice { QuestionId = questions[4].Id, ChoiceText = "A database query", IsCorrect = false, Name = "C19" },
                new Choice { QuestionId = questions[4].Id, ChoiceText = "A loop statement", IsCorrect = false, Name = "C20" }
            );

            // Choices for Q6
            context.Choices.AddRange(
                new Choice { QuestionId = questions[5].Id, ChoiceText = "IQueryable allows deferred execution", IsCorrect = true, Name = "C21" },
                new Choice { QuestionId = questions[5].Id, ChoiceText = "IEnumerable is faster", IsCorrect = false, Name = "C22" },
                new Choice { QuestionId = questions[5].Id, ChoiceText = "No difference", IsCorrect = false, Name = "C23" },
                new Choice { QuestionId = questions[5].Id, ChoiceText = "IQueryable is deprecated", IsCorrect = false, Name = "C24" }
            );

            // Choices for Q7
            context.Choices.AddRange(
                new Choice { QuestionId = questions[6].Id, ChoiceText = "2x", IsCorrect = true, Name = "C25" },
                new Choice { QuestionId = questions[6].Id, ChoiceText = "x", IsCorrect = false, Name = "C26" },
                new Choice { QuestionId = questions[6].Id, ChoiceText = "x^2", IsCorrect = false, Name = "C27" },
                new Choice { QuestionId = questions[6].Id, ChoiceText = "2", IsCorrect = false, Name = "C28" }
            );

            // Choices for Q8
            context.Choices.AddRange(
                new Choice { QuestionId = questions[7].Id, ChoiceText = "x^2 + C", IsCorrect = true, Name = "C29" },
                new Choice { QuestionId = questions[7].Id, ChoiceText = "2x + C", IsCorrect = false, Name = "C30" },
                new Choice { QuestionId = questions[7].Id, ChoiceText = "x + C", IsCorrect = false, Name = "C31" },
                new Choice { QuestionId = questions[7].Id, ChoiceText = "2", IsCorrect = false, Name = "C32" }
            );

            await context.SaveChangesAsync();
        }

        private static async Task<List<Exam>> CreateExams(
            ApplicationDbContext context, List<Course> courses, List<Instructor> instructors)
        {
            var exams = new List<Exam>();

            if (!context.Exams.Any())
            {
                var examData = new[]
                {
                    new { Name = "CS101 Quiz 1", Type = ExamType.Quiz, Questions = 4, Score = 20, Duration = 30, CourseId = courses[0].Id, InstructorId = instructors[0].Id, Auto = false },
                    new { Name = "CS101 Final Exam", Type = ExamType.Final, Questions = 6, Score = 100, Duration = 120, CourseId = courses[0].Id, InstructorId = instructors[0].Id, Auto = true },
                    new { Name = "CS201 Quiz 1", Type = ExamType.Quiz, Questions = 3, Score = 15, Duration = 25, CourseId = courses[1].Id, InstructorId = instructors[0].Id, Auto = true },
                    new { Name = "CS301 Final Exam", Type = ExamType.Final, Questions = 5, Score = 100, Duration = 90, CourseId = courses[2].Id, InstructorId = instructors[2].Id, Auto = true },
                    new { Name = "MATH101 Quiz 1", Type = ExamType.Quiz, Questions = 2, Score = 10, Duration = 20, CourseId = courses[3].Id, InstructorId = instructors[1].Id, Auto = false }
                };

                foreach (var data in examData)
                {
                    var exam = new Exam
                    {
                        Name = data.Name,
                        ExamType = data.Type,
                        NumberOfQuestions = data.Questions,
                        MaxScore = data.Score,
                        DurationInMinutes = data.Duration,
                        CourseId = data.CourseId,
                        InstructorId = data.InstructorId,
                        IsAutoGenerated = data.Auto,
                        StartDate = DateTime.UtcNow.AddDays(-7),
                        EndDate = DateTime.UtcNow.AddDays(30)
                    };
                    context.Exams.Add(exam);
                    exams.Add(exam);
                }

                await context.SaveChangesAsync();
            }
            else
            {
                exams = await context.Exams.ToListAsync();
            }

            return exams;
        }

        private static async Task AssignQuestionsToExams(
            ApplicationDbContext context, List<Exam> exams, List<Question> questions)
        {
            if (!context.ExamQuestions.Any())
            {
                // CS101 Quiz 1 - Manual (4 questions: 2 simple, 1 medium, 1 hard)
                context.ExamQuestions.AddRange(
                    new ExamQuestion { ExamId = exams[0].Id, QuestionId = questions[0].Id, QuestionOrder = 1, Name = "EQ1" },
                    new ExamQuestion { ExamId = exams[0].Id, QuestionId = questions[1].Id, QuestionOrder = 2, Name = "EQ2" },
                    new ExamQuestion { ExamId = exams[0].Id, QuestionId = questions[2].Id, QuestionOrder = 3, Name = "EQ3" },
                    new ExamQuestion { ExamId = exams[0].Id, QuestionId = questions[4].Id, QuestionOrder = 4, Name = "EQ4" }
                );

                // CS101 Final - Auto (6 questions: 2 simple, 2 medium, 2 hard)
                context.ExamQuestions.AddRange(
                    new ExamQuestion { ExamId = exams[1].Id, QuestionId = questions[0].Id, QuestionOrder = 1, Name = "EQ5" },
                    new ExamQuestion { ExamId = exams[1].Id, QuestionId = questions[1].Id, QuestionOrder = 2, Name = "EQ6" },
                    new ExamQuestion { ExamId = exams[1].Id, QuestionId = questions[2].Id, QuestionOrder = 3, Name = "EQ7" },
                    new ExamQuestion { ExamId = exams[1].Id, QuestionId = questions[3].Id, QuestionOrder = 4, Name = "EQ8" },
                    new ExamQuestion { ExamId = exams[1].Id, QuestionId = questions[4].Id, QuestionOrder = 5, Name = "EQ9" },
                    new ExamQuestion { ExamId = exams[1].Id, QuestionId = questions[5].Id, QuestionOrder = 6, Name = "EQ10" }
                );

                // MATH101 Quiz 1 - Manual (2 questions)
                context.ExamQuestions.AddRange(
                    new ExamQuestion { ExamId = exams[4].Id, QuestionId = questions[6].Id, QuestionOrder = 1, Name = "EQ11" },
                    new ExamQuestion { ExamId = exams[4].Id, QuestionId = questions[7].Id, QuestionOrder = 2, Name = "EQ12" }
                );

                await context.SaveChangesAsync();
            }
        }

        private static async Task EnrollStudents(
            ApplicationDbContext context, List<Student> students, List<Course> courses)
        {
            if (!context.Enrollments.Any())
            {
                // Student 1 - Ali (CS101, CS201, MATH101)
                context.Enrollments.AddRange(
                    new Enrollment { StudentId = students[0].Id, CourseId = courses[0].Id, Name = "E1" },
                    new Enrollment { StudentId = students[0].Id, CourseId = courses[1].Id, Name = "E2" },
                    new Enrollment { StudentId = students[0].Id, CourseId = courses[3].Id, Name = "E3" }
                );

                // Student 2 - Sara (CS101, CS301)
                context.Enrollments.AddRange(
                    new Enrollment { StudentId = students[1].Id, CourseId = courses[0].Id, Name = "E4" },
                    new Enrollment { StudentId = students[1].Id, CourseId = courses[2].Id, Name = "E5" }
                );

                // Student 3 - Omar (CS101, MATH101)
                context.Enrollments.AddRange(
                    new Enrollment { StudentId = students[2].Id, CourseId = courses[0].Id, Name = "E6" },
                    new Enrollment { StudentId = students[2].Id, CourseId = courses[3].Id, Name = "E7" }
                );

                // Student 4 - Nour (CS201, CS301)
                context.Enrollments.AddRange(
                    new Enrollment { StudentId = students[3].Id, CourseId = courses[1].Id, Name = "E8" },
                    new Enrollment { StudentId = students[3].Id, CourseId = courses[2].Id, Name = "E9" }
                );

                // Student 5 - Mona (CS101)
                context.Enrollments.Add(
                    new Enrollment { StudentId = students[4].Id, CourseId = courses[0].Id, Name = "E10" }
                );

                await context.SaveChangesAsync();
            }
        }

        private static async Task AssignExamsToStudents(
            ApplicationDbContext context, List<Student> students, List<Exam> exams, List<Enrollment> enrollments)
        {
            if (!context.StudentExamAssignments.Any())
            {
                // Get CS101 students enrollments
                var cs101Enrollments = enrollments.Where(e => e.CourseId == exams[0].CourseId).ToList();

                foreach (var enrollment in cs101Enrollments)
                {
                    // Assign CS101 Quiz 1
                    context.StudentExamAssignments.Add(new StudentExamAssignment
                    {
                        StudentId = enrollment.StudentId,
                        ExamId = exams[0].Id,
                        EnrollmentId = enrollment.Id,
                        Name = $"SEA-{enrollment.StudentId}-{exams[0].Id}"
                    });

                    // Assign CS101 Final
                    context.StudentExamAssignments.Add(new StudentExamAssignment
                    {
                        StudentId = enrollment.StudentId,
                        ExamId = exams[1].Id,
                        EnrollmentId = enrollment.Id,
                        Name = $"SEA-{enrollment.StudentId}-{exams[1].Id}"
                    });
                }

                // Get MATH101 students enrollments
                var math101Enrollments = enrollments.Where(e => e.CourseId == exams[4].CourseId).ToList();

                foreach (var enrollment in math101Enrollments)
                {
                    // Assign MATH101 Quiz 1
                    context.StudentExamAssignments.Add(new StudentExamAssignment
                    {
                        StudentId = enrollment.StudentId,
                        ExamId = exams[4].Id,
                        EnrollmentId = enrollment.Id,
                        Name = $"SEA-{enrollment.StudentId}-{exams[4].Id}"
                    });
                }

                await context.SaveChangesAsync();
            }
        }
    }
}