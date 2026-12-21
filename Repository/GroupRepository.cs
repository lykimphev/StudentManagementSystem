using Microsoft.EntityFrameworkCore;
using StudentManagement_System.Data;
using StudentManagement_System.Models;
using StudentManagement_System.Repository.Interface;

namespace StudentManagement_System.Repository
{
    public class GroupRepository : IGroupRepository
    {
        private readonly ApplicationDbContext _context;

        public GroupRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Group>> GetAllGroup()
        {
            return await _context.TblGroup
                .Include(g => g.Semester).ThenInclude(s => s!.Year).ThenInclude(y => y!.Promotion)
                .Include(g => g.Semester).ThenInclude(s => s!.Year).ThenInclude(y => y!.Grade)
                .Include(g => g.Teacher)
                .Include(g => g.StudyTime)
                .Include(g => g.Room).ThenInclude(r => r!.Building)
                .OrderBy(g => g.Id)
                .ToListAsync();
        }

        public async Task<Group?> GetGroupById(int id)
        {
            return await _context.TblGroup.FirstOrDefaultAsync(g => g.Id == id);
        }

        public async Task<Group> CreateGroup(Group group)
        {
            _context.TblGroup.Add(group);
            await _context.SaveChangesAsync();
            return group;
        }

        public async Task<Group> UpdateGroup(Group group)
        {
            _context.TblGroup.Update(group);
            await _context.SaveChangesAsync();
            return group;
        }

        public async Task<bool> DeleteGroup(Group group)
        {
            _context.TblGroup.Remove(group);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
