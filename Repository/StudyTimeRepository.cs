using Microsoft.EntityFrameworkCore;
using StudentManagement_System.Data;
using StudentManagement_System.Models;
using StudentManagement_System.Repository.Interface;

namespace StudentManagement_System.Repository
{
    public class StudyTimeRepository : IStudyTimeRepository
    {
        private readonly ApplicationDbContext _context;
        public StudyTimeRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<StudyTime>> GetAllStudyTime()
        {
            var data = await _context.TblStudyTime.OrderBy(x => x.Id).ToListAsync();
            return data;
        }
        public async Task<StudyTime?> GetStudyTimeById(int studyId)
        {
            var data = await _context.TblStudyTime.FirstOrDefaultAsync(x => x.Id == studyId);
            return data;
        }
        public async Task<StudyTime> CreateStudyTime(StudyTime studyTime)
        {
            await _context.TblStudyTime.AddAsync(studyTime);
            await _context.SaveChangesAsync();
            return studyTime;
        }
        public async Task<StudyTime> UpdateStudyTime(StudyTime studyTime)
        {
            _context.TblStudyTime.Update(studyTime);
            await _context.SaveChangesAsync();
            return studyTime;
        }
        public async Task<StudyTime> DeleteStudyTime(StudyTime studyTime)
        {
            _context.TblStudyTime.Remove(studyTime);
            await _context.SaveChangesAsync();
            return studyTime;
        }
    }
}
