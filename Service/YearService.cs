using AutoMapper;
using StudentManagement_System.Dto.Request;
using StudentManagement_System.Dto.Response;
using StudentManagement_System.Models;
using StudentManagement_System.Repository.Interface;
using StudentManagement_System.Service.Interface;

namespace StudentManagement_System.Service
{
    public class YearService : IYearService
    {
        private readonly IYearRepository _yearRepository;
        private readonly IPromotionRepository _promotionRepository;
        private readonly IGradeRepository _gradeRepository;
        private readonly IMapper _mapper;

        public YearService(
            IYearRepository yearRepository,
            IPromotionRepository promotionRepository,
            IGradeRepository gradeRepository,
            IMapper mapper)
        {
            _yearRepository = yearRepository;
            _promotionRepository = promotionRepository;
            _gradeRepository = gradeRepository;
            _mapper = mapper;
        }

        public async Task<List<YearResDto>> GetAllYear()
        {
            var data = await _yearRepository.GetAllYear();
            return _mapper.Map<List<YearResDto>>(data);
        }

        public async Task<YearResDto> GetYearById(int id)
        {
            var data = await _yearRepository.GetYearById(id);
            if (data == null)
            {
                throw new Exception("Year not found!");
            }
            return _mapper.Map<YearResDto>(data);
        }

        public async Task<YearResDto> SaveChangeYear(YearReqDto req)
        {
            if (req == null)
            {
                throw new Exception("Year can't be empty");
            }

            if (await _promotionRepository.GetPromotionById(req.PromotionId) == null)
            {
                throw new InvalidOperationException("Promotion not found!");
            }

            if (await _gradeRepository.GetGradeById(req.GradeId) == null)
            {
                throw new InvalidOperationException("Grade not found!");
            }

            if (req.EndDate <= req.StartDate)
            {
                throw new InvalidOperationException("End date must be after start date.");
            }

            Year year;
            if (req.Id == 0)
            {
                year = _mapper.Map<Year>(req);
                year = await _yearRepository.CreateYear(year);
            }
            else
            {
                var data = await _yearRepository.GetYearById(req.Id);
                if (data == null)
                {
                    throw new Exception("Year not found!");
                }

                _mapper.Map(req, data);
                await _yearRepository.UpdateYear(data);
                year = data;
            }

            return _mapper.Map<YearResDto>(year);
        }

        public async Task<YearResDto> DeleteYear(int id)
        {
            var data = await _yearRepository.GetYearById(id);
            if (data == null)
            {
                throw new Exception("ID not found!!");
            }

            await _yearRepository.DeleteYear(data);
            return _mapper.Map<YearResDto>(data);
        }
    }
}
