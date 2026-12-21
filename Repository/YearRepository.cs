using StudentManagement_System.Data;
using StudentManagement_System.Repository.Interface;
using StudentManagement_System.Models;
using Microsoft.EntityFrameworkCore;

namespace StudentManagement_System.Repository
{
    public class YearRepository : IYearRepository
    {
        private readonly ApplicationDbContext _context;
        public YearRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Year>> GetAllYear()
        {
            var data = await _context.TblYear
                .Include(x => x.Promotion)
                .Include(x => x.Grade)
                .OrderBy(x => x.Id)
                .ToListAsync();
            return data;
        }

        public async Task<Year?> GetYearById(int id)
        {
            var data = await _context.TblYear.FirstOrDefaultAsync(x => x.Id == id);
            return data;
        }

        public async Task<Year> CreateYear(Year year)
        {
            await _context.TblYear.AddAsync(year);
            await _context.SaveChangesAsync();
            return year;
        }

        public async Task<Year> UpdateYear(Year year)
        {
            _context.TblYear.Update(year);
            await _context.SaveChangesAsync();
            return year;
        }

        public async Task<Year> DeleteYear(Year year)
        {
            _context.TblYear.Remove(year);
            await _context.SaveChangesAsync();
            return year;
        }
    }
}
