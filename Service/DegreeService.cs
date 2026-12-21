using StudentManagement_System.Dto.Request;
using StudentManagement_System.Dto.Response;
using StudentManagement_System.Service.Interface;
using StudentManagement_System.Repository.Interface;
using StudentManagement_System.Models;
using AutoMapper;

namespace StudentManagement_System.Service
{
    public class DegreeService : IDegreeService
    {
        private readonly IDegreeRepository _degreeRepository;
        private readonly IMapper _mapper;
        private readonly IGradeRepository _gradeRepository;

        public DegreeService(IDegreeRepository degreeRepository, IMapper mapper, IGradeRepository gradeRepository)
        {
            _degreeRepository = degreeRepository;
            _mapper = mapper;
            _gradeRepository = gradeRepository;
        }

        public async Task<List<DegreeResDto>> GetAllDegree()
        {
            var data = await _degreeRepository.GetAllDegree();
            return _mapper.Map<List<DegreeResDto>>(data);
        }

        public async Task<DegreeResDto> SaveChangeDegree(DegreeReqDto degreeRequest)
        {
            Degree degree;

            if (degreeRequest == null)
            {
                throw new Exception("Degree can't be null");
            }

            if (degreeRequest.Id == 0)
            {
                degree = _mapper.Map<Degree>(degreeRequest);
                degree = await _degreeRepository.CreateDegree(degree);
            }
            else
            {
                var data = await _degreeRepository.GetDegreeById(degreeRequest.Id);

                if (data == null)
                {
                    throw new Exception("Degree not found");
                }
                else
                {
                    _mapper.Map(degreeRequest, data);
                    await _degreeRepository.UpdateDegree(data);
                    degree = data;
                }
            }

            return _mapper.Map<DegreeResDto>(degree);
        }

        public async Task<DegreeResDto> GetDegreeById(int id)
        {
            var data = await _degreeRepository.GetDegreeById(id);

            if (data == null)
            {
                return null!;
            }

            return _mapper.Map<DegreeResDto>(data);
        }

        public async Task<DegreeResDto> DeleteDegree(int id)
        {
            var degree = await _degreeRepository.GetDegreeById(id);

            if (degree == null)
            {
                throw new Exception("Degree not found");
            }

            if (await _gradeRepository.HasGradeInDegree(id))
            {
                throw new InvalidOperationException("Can't delete this degree because it still has grades.");
            }

            await _degreeRepository.DeleteDegree(degree);
            return _mapper.Map<DegreeResDto>(degree);
        }
    }
}
