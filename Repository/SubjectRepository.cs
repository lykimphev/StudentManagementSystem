using Microsoft.EntityFrameworkCore;
using StudentManagement_System.Data;
using StudentManagement_System.Models;
using StudentManagement_System.Repository.Interface;

namespace StudentManagement_System.Repository
{
    public class SubjectRepository : ISubjectRepository
    {
        private readonly ApplicationDbContext _context;

        public SubjectRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Subject>> GetAllSubject()
        {
            return await _context.TblSubject
                .Include(s => s.SubjectGroup)
                .OrderBy(s => s.Id)
                .ToListAsync();
        }

        public async Task<Subject?> GetSubjectById(int id)
        {
            return await _context.TblSubject.FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<Subject> CreateSubject(Subject subject)
        {
            _context.TblSubject.Add(subject);
            await _context.SaveChangesAsync();
            return subject;
        }

        public async Task<Subject> UpdateSubject(Subject subject)
        {
            _context.TblSubject.Update(subject);
            await _context.SaveChangesAsync();
            return subject;
        }

        public async Task<bool> DeleteSubject(Subject subject)
        {
            _context.TblSubject.Remove(subject);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
