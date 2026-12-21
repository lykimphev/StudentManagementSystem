using Microsoft.EntityFrameworkCore;
using StudentManagement_System.Data;
using StudentManagement_System.Models;
using StudentManagement_System.Repository.Interface;

namespace StudentManagement_System.Repository
{
    public class SubjectGroupRepository : ISubjectGroupRepository
    {
        private readonly ApplicationDbContext _context;

        public SubjectGroupRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<SubjectGroup>> GetAllSubjectGroup()
        {
            return await _context.TblSubjectGroup
                .OrderBy(sg => sg.Id)
                .ToListAsync();
        }

        public async Task<SubjectGroup?> GetSubjectGroupById(int id)
        {
            return await _context.TblSubjectGroup.FirstOrDefaultAsync(sg => sg.Id == id);
        }

        public async Task<SubjectGroup> CreateSubjectGroup(SubjectGroup subjectGroup)
        {
            _context.TblSubjectGroup.Add(subjectGroup);
            await _context.SaveChangesAsync();
            return subjectGroup;
        }

        public async Task<SubjectGroup> UpdateSubjectGroup(SubjectGroup subjectGroup)
        {
            _context.TblSubjectGroup.Update(subjectGroup);
            await _context.SaveChangesAsync();
            return subjectGroup;
        }

        public async Task<bool> DeleteSubjectGroup(SubjectGroup subjectGroup)
        {
            _context.TblSubjectGroup.Remove(subjectGroup);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
