using StudentManagement_System.Models;

namespace StudentManagement_System.Repository.Interface
{
    public interface IPromotionRepository
    {
        Task<List<Promotion>> GetAllPromotion();
        Task<Promotion?> GetPromotionById(int id);
        Task<Promotion> CreatePromotion(Promotion promotion);
        Task<Promotion> UpdatePromotion(Promotion promotion);
        Task<Promotion> DeletePromotion(Promotion promotion);
    }
}
