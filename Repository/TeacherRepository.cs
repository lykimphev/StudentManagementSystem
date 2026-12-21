using StudentManagement_System.Data;
using StudentManagement_System.Repository.Interface;
using StudentManagement_System.Models;
using Microsoft.EntityFrameworkCore;

namespace StudentManagement_System.Repository
{
    public class TeacherRepository : ITeacherRepository
    {
        private readonly ApplicationDbContext _context;
        public TeacherRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Teacher>> GetAllTeacher()
        {
            var data = await _context.TblTeacher
                .OrderBy(x => x.Id)
                .ToListAsync();
            return data;
        }

        public async Task<Teacher?> GetTeacherById(int id)
        {
            var data = await _context.TblTeacher.FirstOrDefaultAsync(x => x.Id == id);
            return data;
        }

        public async Task<Teacher> CreateTeacher(Teacher teacher)
        {
            await _context.TblTeacher.AddAsync(teacher);
            await _context.SaveChangesAsync();
            return teacher;
        }

        public async Task<Teacher> UpdateTeacher(Teacher teacher)
        {
            _context.TblTeacher.Update(teacher);
            await _context.SaveChangesAsync();
            return teacher;
        }

        public async Task<Teacher> DeleteTeacher(Teacher teacher)
        {
            _context.TblTeacher.Remove(teacher);
            await _context.SaveChangesAsync();
            return teacher; 
        }
    }
}
