using AutoMapper;
using StudentManagement_System.Dto.Request;
using StudentManagement_System.Dto.Response;
using StudentManagement_System.Models;
using StudentManagement_System.Repository.Interface;
using StudentManagement_System.Service.Interface;

namespace StudentManagement_System.Service
{
    public class GradeService : IGradeService
    {
        private readonly IGradeRepository _gradeRepository;
        private readonly IDegreeRepository _degreeRepository;
        private readonly IMapper _mapper;

        public GradeService(IGradeRepository gradeRepository, IMapper mapper, IDegreeRepository degreeRepository)
        {
            _gradeRepository = gradeRepository;
            _mapper = mapper;
            _degreeRepository = degreeRepository;
        }

        public async Task<List<GradeResDto>> GetAllGrade()
        {
            var data = await _gradeRepository.GetAllGrade();
            return _mapper.Map<List<GradeResDto>>(data);
        }

        public async Task<GradeResDto> GetGradeById(int id)
        {
            var data = await _gradeRepository.GetGradeById(id);
            if (data == null)
            {
                throw new Exception("Grade not found!");
            }
            return _mapper.Map<GradeResDto>(data);
        }

        public async Task<GradeResDto> SaveChangeGrade(GradeReqDto gradeRequest)
        {
            if (gradeRequest == null)
            {
                throw new Exception("Grade can't be null");
            }

            if (await _degreeRepository.GetDegreeById(gradeRequest.DegreeId) == null)
            {
                throw new InvalidOperationException("Degree not found.");
            }

            Grade grade;
            if (gradeRequest.Id == 0)
            {
                grade = _mapper.Map<Grade>(gradeRequest);
                grade = await _gradeRepository.CreateGrade(grade);
            }
            else
            {
                var data = await _gradeRepository.GetGradeById(gradeRequest.Id);
                if (data == null)
                {
                    throw new Exception("Grade not found!");
                }

                _mapper.Map(gradeRequest, data);
                await _gradeRepository.UpdateGrade(data);
                grade = data;
            }

            return _mapper.Map<GradeResDto>(grade);
        }

        public async Task<GradeResDto> DeleteGrade(int id)
        {
            var data = await _gradeRepository.GetGradeById(id);
            if (data == null)
            {
                throw new Exception("ID not found!!");
            }

            await _gradeRepository.DeleteGrade(data);
            return _mapper.Map<GradeResDto>(data);
        }
    }
}
