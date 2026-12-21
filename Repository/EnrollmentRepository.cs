using StudentManagement_System.Data;
using StudentManagement_System.Repository.Interface;
using StudentManagement_System.Models;
using Microsoft.EntityFrameworkCore;

namespace StudentManagement_System.Repository
{
    public class EnrollmentRepository : IEnrollmentRepository
    {
        private readonly ApplicationDbContext _context;
        public EnrollmentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Enrollment>> GetAllEnrollment()
        {
            var data = await _context.TblEnrollment
                .Include(g => g.Grade)
                .Include(s => s.Student)
                .Include(p => p.Promotion)
                .OrderBy(e => e.Id)
                .ToListAsync();
            return data;
        }

        public async Task<Enrollment?> GetEnrollmentById(int id)
        {
            var data = await _context.TblEnrollment.FirstOrDefaultAsync(x => x.Id == id);
            return data;
        }

        public async Task<Enrollment> CreateEnrollment(Enrollment enrollment)
        {
            await _context.TblEnrollment.AddAsync(enrollment);
            await _context.SaveChangesAsync();
            return enrollment;
        }

        public async Task<Enrollment> UpdateEnrollment(Enrollment enrollment)
        {
            _context.TblEnrollment.Update(enrollment);
            await _context.SaveChangesAsync();
            return enrollment;
        }

        public async Task<Enrollment> DeleteEnrollment(Enrollment enrollment)
        {
            _context.TblEnrollment.Remove(enrollment);
            await _context.SaveChangesAsync();
            return enrollment;
        }
    }
}
