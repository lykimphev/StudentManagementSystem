using Microsoft.EntityFrameworkCore;
using StudentManagement_System.Data;
using StudentManagement_System.Models;
using StudentManagement_System.Repository.Interface;

namespace StudentManagement_System.Repository
{
    public class PromotionRepository : IPromotionRepository
    {
        private readonly ApplicationDbContext _context;

        public PromotionRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Promotion>> GetAllPromotion()
        {
            var data = await _context.TblPromotion
                .Include(x => x.Degree)
                .OrderBy(x => x.Id)
                .ToListAsync();
            return data;
        }

        public async Task<Promotion?> GetPromotionById(int id)
        {
            var data = await _context.TblPromotion.FirstOrDefaultAsync(x => x.Id == id);
            return data;
        }

        public async Task<Promotion> CreatePromotion(Promotion promotion)
        {
            await _context.TblPromotion.AddAsync(promotion);
            await _context.SaveChangesAsync();
            return promotion;
        }

        public async Task<Promotion> UpdatePromotion(Promotion promotion)
        {
            _context.TblPromotion.Update(promotion);
            await _context.SaveChangesAsync();
            return promotion;
        }

        public async Task<Promotion> DeletePromotion(Promotion promotion)
        {
            _context.TblPromotion.Remove(promotion);
            await _context.SaveChangesAsync();
            return promotion;
        }
    }
}
