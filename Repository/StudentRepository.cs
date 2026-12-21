using Microsoft.EntityFrameworkCore;
using StudentManagement_System.Data;
using StudentManagement_System.Models;
using StudentManagement_System.Repository.Interface;

namespace StudentManagement_System.Repository
{
    public class StudentRepository : IStudentRepository
    {
        private readonly ApplicationDbContext _context;

        public StudentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Student>> GetAllStudent()
        {
            var data = await _context.TblStudent.OrderBy(x => x.ID).ToListAsync();
            return data;
        }

        public async Task<Student?> GetStudentById(int id)
        {
            var data = await _context.TblStudent.FirstOrDefaultAsync(x => x.ID == id);
            return data;
        }

        public async Task<bool> IsCodeUsed(string code, int exceptId)
        {
            return await _context.TblStudent.AnyAsync(x => x.StudentCode == code && x.ID != exceptId);
        }

        public async Task<Student> CreateStudent(Student student)
        {
            await _context.TblStudent.AddAsync(student);
            await _context.SaveChangesAsync();
            return student;
        }

        public async Task<Student> UpdateStudent(Student student)
        {
            _context.TblStudent.Update(student);
            await _context.SaveChangesAsync();
            return student;
        }

        public async Task<Student> DeleteStudent(Student student)
        {
            _context.TblStudent.Remove(student);
            await _context.SaveChangesAsync();
            return student;
        }
    }
}
