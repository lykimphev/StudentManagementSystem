using Microsoft.EntityFrameworkCore;
using StudentManagement_System.Data;
using StudentManagement_System.Models;
using StudentManagement_System.Repository.Interface;

namespace StudentManagement_System.Repository
{
    public class GradeRepository : IGradeRepository
    {
        private readonly ApplicationDbContext _context;

        public GradeRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Grade>> GetAllGrade()
        {
            var data = await _context.TblGrade
                .Include(x => x.Degree)
                .OrderBy(x => x.Id)
                .ToListAsync();
            return data;
        }

        public async Task<Grade?> GetGradeById(int id)
        {
            var data = await _context.TblGrade.FirstOrDefaultAsync(x => x.Id == id);
            return data;
        }

        public async Task<bool> HasGradeInDegree(int degreeId)
        {
            return await _context.TblGrade.AnyAsync(x => x.DegreeId == degreeId);
        }

        public async Task<Grade> CreateGrade(Grade grade)
        {
            await _context.TblGrade.AddAsync(grade);
            await _context.SaveChangesAsync();
            return grade;
        }

        public async Task<Grade> UpdateGrade(Grade grade)
        {
            _context.TblGrade.Update(grade);
            await _context.SaveChangesAsync();
            return grade;
        }

        public async Task<Grade> DeleteGrade(Grade grade)
        {
            _context.TblGrade.Remove(grade);
            await _context.SaveChangesAsync();
            return grade;
        }
    }
}
