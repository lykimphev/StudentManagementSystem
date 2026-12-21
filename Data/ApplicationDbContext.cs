using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using StudentManagement_System.Models;

namespace StudentManagement_System.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
    
        public DbSet<Student> TblStudent { get; set; }
        public DbSet<Degree> TblDegree { get; set; }
        public DbSet<Grade> TblGrade { get; set; }
        public DbSet<Promotion> TblPromotion { get; set; }
        public DbSet<Year> TblYear { get; set; }
        public DbSet<Semester> TblSemester { get; set; }
        public DbSet<Enrollment> TblEnrollment { get; set; }
        public DbSet<Teacher> TblTeacher { get; set; }
        public DbSet<StudyTime> TblStudyTime { get; set; }
        public DbSet<Building> TblBuilding { get; set; }
        public DbSet<Room> TblRoom { get; set; }
        public DbSet<Group> TblGroup { get; set; }
        public DbSet<StudentGroup> TblStudentGroup { get; set; }
        public DbSet<SubjectGroup> TblSubjectGroup { get; set; }
        public DbSet<Subject> TblSubject { get; set; }
        public DbSet<Score> TblScore { get; set; }
    }
}
