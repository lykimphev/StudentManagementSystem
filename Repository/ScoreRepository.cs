using Microsoft.EntityFrameworkCore;
using StudentManagement_System.Data;
using StudentManagement_System.Models;
using StudentManagement_System.Repository.Interface;

namespace StudentManagement_System.Repository
{
    public class ScoreRepository : IScoreRepository
    {
        private readonly ApplicationDbContext _context;

        public ScoreRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Score>> GetAllScore()
        {
            return await _context.TblScore
                .Include(sc => sc.Semester).ThenInclude(s => s!.Year).ThenInclude(y => y!.Promotion)
                .Include(sc => sc.Semester).ThenInclude(s => s!.Year).ThenInclude(y => y!.Grade)
                .Include(sc => sc.StudentGroup).ThenInclude(sg => sg!.Group)
                .Include(sc => sc.StudentGroup).ThenInclude(sg => sg!.Student)
                .Include(sc => sc.Subject).ThenInclude(sub => sub!.SubjectGroup)
                .OrderBy(sc => sc.Id)
                .ToListAsync();
        }

        public async Task<Score?> GetScoreById(int id)
        {
            return await _context.TblScore.FirstOrDefaultAsync(sc => sc.Id == id);
        }

        public async Task<Score> CreateScore(Score score)
        {
            _context.TblScore.Add(score);
            await _context.SaveChangesAsync();
            return score;
        }

        public async Task<Score> UpdateScore(Score score)
        {
            _context.TblScore.Update(score);
            await _context.SaveChangesAsync();
            return score;
        }

        public async Task<bool> DeleteScore(Score score)
        {
            _context.TblScore.Remove(score);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
