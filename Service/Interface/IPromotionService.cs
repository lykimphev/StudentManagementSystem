using StudentManagement_System.Dto.Request;
using StudentManagement_System.Dto.Response;

namespace StudentManagement_System.Service.Interface
{
    public interface IPromotionService
    {
        Task<List<PromotionResDto>> GetAllPromotion();
        Task<PromotionResDto> GetPromotionById(int id);
        Task<PromotionResDto> SaveChangePromotion(PromotionReqDto req);
        Task<PromotionResDto> DeletePromotion(int id);
    }
}
