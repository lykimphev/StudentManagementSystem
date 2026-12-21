using Microsoft.EntityFrameworkCore;
using StudentManagement_System.Data;
using StudentManagement_System.Models;
using StudentManagement_System.Repository.Interface;

namespace StudentManagement_System.Repository
{
    public class DegreeRepository : IDegreeRepository
    {
        private readonly ApplicationDbContext _context;

        public DegreeRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Degree>> GetAllDegree()
        {
            var data = await _context.TblDegree.OrderBy(x => x.Id).ToListAsync();
            return data;
        }

        public async Task<Degree?> GetDegreeById(int id)
        {
            var data = await _context.TblDegree.FirstOrDefaultAsync(x => x.Id == id);
            return data;
        }

        public async Task<Degree> CreateDegree(Degree degree)
        {
            await _context.TblDegree.AddAsync(degree);
            await _context.SaveChangesAsync();
            return degree;
        }

        public async Task<Degree> UpdateDegree(Degree degree)
        {
            _context.TblDegree.Update(degree);
            await _context.SaveChangesAsync();
            return degree;
        }

        public async Task<Degree> DeleteDegree(Degree degree)
        {
            _context.TblDegree.Remove(degree);
            await _context.SaveChangesAsync();
            return degree;
        }
    }
}
