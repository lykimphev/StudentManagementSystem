using Microsoft.EntityFrameworkCore;
using StudentManagement_System.Data;
using StudentManagement_System.Models;
using StudentManagement_System.Repository.Interface;

namespace StudentManagement_System.Repository
{
    public class StudentGroupRepository : IStudentGroupRepository
    {
        private readonly ApplicationDbContext _context;

        public StudentGroupRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<StudentGroup>> GetAllStudentGroup()
        {
            return await _context.TblStudentGroup
                .Include(sg => sg.Group)
                .Include(sg => sg.Student)
                .OrderBy(sg => sg.Id)
                .ToListAsync();
        }

        public async Task<StudentGroup?> GetStudentGroupById(int id)
        {
            return await _context.TblStudentGroup.FirstOrDefaultAsync(sg => sg.Id == id);
        }

        public async Task<StudentGroup> CreateStudentGroup(StudentGroup studentGroup)
        {
            _context.TblStudentGroup.Add(studentGroup);
            await _context.SaveChangesAsync();
            return studentGroup;
        }

        public async Task<StudentGroup> UpdateStudentGroup(StudentGroup studentGroup)
        {
            _context.TblStudentGroup.Update(studentGroup);
            await _context.SaveChangesAsync();
            return studentGroup;
        }

        public async Task<bool> DeleteStudentGroup(StudentGroup studentGroup)
        {
            _context.TblStudentGroup.Remove(studentGroup);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
