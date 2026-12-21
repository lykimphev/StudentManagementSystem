using StudentManagement_System.Data;
using StudentManagement_System.Repository.Interface;
using StudentManagement_System.Models;
using Microsoft.EntityFrameworkCore;

namespace StudentManagement_System.Repository
{
    public class SemesterRepository : ISemesterRepository
    {
        private readonly ApplicationDbContext _context;
        public SemesterRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Semester>> GetAllSemester()
        {
            var data = await _context.TblSemester
                .Include(s => s.Year)
                .OrderBy(s => s.Id)
                .ToListAsync();
            return data;
        }

        public async Task<Semester?> GetSemesterById(int id)
        {
            var data = await _context.TblSemester.FirstOrDefaultAsync(s => s.Id == id);
            return data;
        }

        public async Task<Semester> CreateSemester(Semester semester)
        {
            await _context.TblSemester.AddAsync(semester);
            await _context.SaveChangesAsync();
            return semester;
        }

        public async Task<Semester> UpdateSemester(Semester semester)
        {
            _context.TblSemester.Update(semester);
            await _context.SaveChangesAsync();
            return semester;
        }

        public async Task<Semester> DeleteSemester(Semester semester)
        {
            _context.TblSemester.Remove(semester);
            await _context.SaveChangesAsync();
            return semester;

        }


    }
}
