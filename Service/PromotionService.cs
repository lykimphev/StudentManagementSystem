using AutoMapper;
using StudentManagement_System.Dto.Request;
using StudentManagement_System.Dto.Response;
using StudentManagement_System.Models;
using StudentManagement_System.Repository.Interface;
using StudentManagement_System.Service.Interface;

namespace StudentManagement_System.Service
{
    public class PromotionService : IPromotionService
    {
        private readonly IPromotionRepository _promotionRepository;
        private readonly IDegreeRepository _degreeRepository;
        private readonly IMapper _mapper;

        public PromotionService(IMapper mapper, IPromotionRepository promotionRepository, IDegreeRepository degreeRepository)
        {
            _mapper = mapper;
            _promotionRepository = promotionRepository;
            _degreeRepository = degreeRepository;
        }

        public async Task<List<PromotionResDto>> GetAllPromotion()
        {
            var data = await _promotionRepository.GetAllPromotion();
            return _mapper.Map<List<PromotionResDto>>(data);
        }

        public async Task<PromotionResDto> GetPromotionById(int id)
        {
            var data = await _promotionRepository.GetPromotionById(id);
            if (data == null)
            {
                throw new Exception("Promotion not found!");
            }
            return _mapper.Map<PromotionResDto>(data);
        }

        public async Task<PromotionResDto> SaveChangePromotion(PromotionReqDto req)
        {
            if (req == null)
            {
                throw new Exception("Promotion can't be empty");
            }

            if (await _degreeRepository.GetDegreeById(req.DegreeId) == null)
            {
                throw new InvalidOperationException("Degree not found!");
            }

            if (req.EndDate <= req.StartDate)
            {
                throw new InvalidOperationException("End date must be after start date.");
            }

            Promotion promotion;
            if (req.Id == 0)
            {
                promotion = _mapper.Map<Promotion>(req);
                promotion = await _promotionRepository.CreatePromotion(promotion);
            }
            else
            {
                var data = await _promotionRepository.GetPromotionById(req.Id);
                if (data == null)
                {
                    throw new Exception("Promotion not found!");
                }

                _mapper.Map(req, data);
                await _promotionRepository.UpdatePromotion(data);
                promotion = data;
            }

            return _mapper.Map<PromotionResDto>(promotion);
        }

        public async Task<PromotionResDto> DeletePromotion(int id)
        {
            var data = await _promotionRepository.GetPromotionById(id);
            if (data == null)
            {
                throw new Exception("ID not found!!");
            }

            await _promotionRepository.DeletePromotion(data);
            return _mapper.Map<PromotionResDto>(data);
        }
    }
}
