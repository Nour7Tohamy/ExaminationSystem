using ExaminationSystem.DTOs.ExamDTOs;

namespace ExaminationSystem.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        // [1] Dbset to convert to table in database ... 
        public DbSet<Student> Students { get; set; }
        public DbSet<Instructor> Instructors { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Exam> Exams { get; set; }
        public DbSet<Question> Questions { get; set; }
        public DbSet<Choice> Choices { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }
        public DbSet<ExamQuestion> ExamQuestions { get; set; }
        public DbSet<StudentExamAssignment> StudentExamAssignments { get; set; }
        public DbSet<StudentExam> StudentExams { get; set; }
        public DbSet<StudentAnswer> StudentAnswers { get; set; }

        // [2] Ctor to pass options to the base DbContext
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }


        // [3] Override OnModelCreating to configure relationships, indexes, and global query filters
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 1. Configure relationships
            modelBuilder.Entity<StudentExamAssignment>()
                .HasOne(s => s.StudentExam)
                .WithOne(e => e.studentExamAssignment)
                .HasForeignKey<StudentExam>(e => e.StudentExamAssignmentId);

            // 2. Configure PreRequisiteCourse self-relationship properly
            modelBuilder.Entity<PreRequsitCourse>()
                .HasOne(p => p.MainCrs)
                .WithMany(c => c.MainCourse)
                .HasForeignKey(p => p.MainCrsId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<PreRequsitCourse>()
                .HasOne(p => p.PreReqCrs)
                .WithMany(c => c.PreRequsitCourses)
                .HasForeignKey(p => p.PreReqCrsId)
                .OnDelete(DeleteBehavior.Restrict);

            // 3. Add indexes for performance
            modelBuilder.Entity<Exam>()
                .HasIndex(e => e.CourseId);

            modelBuilder.Entity<Question>()
                .HasIndex(q => q.InstructorId);

            // 4. Add global query filter for soft delete
            modelBuilder.Entity<Student>().HasQueryFilter(s => !s.IsDeleted);
            modelBuilder.Entity<Instructor>().HasQueryFilter(i => !i.IsDeleted);
            modelBuilder.Entity<Course>().HasQueryFilter(c => !c.IsDeleted);
            modelBuilder.Entity<Question>().HasQueryFilter(c => !c.IsDeleted);
            modelBuilder.Entity<Choice>().HasQueryFilter(c => !c.IsDeleted);
            modelBuilder.Entity<Enrollment>().HasQueryFilter(c => !c.IsDeleted);
            modelBuilder.Entity<StudentAnswer>().HasQueryFilter(c => !c.IsDeleted);
            modelBuilder.Entity<StudentExam>().HasQueryFilter(c => !c.IsDeleted);
            modelBuilder.Entity<PreRequsitCourse>().HasQueryFilter(c => !c.IsDeleted);
            modelBuilder.Entity<ExamQuestion>().HasQueryFilter(c => !c.IsDeleted);
        }
    }
}