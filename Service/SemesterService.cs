using AutoMapper;
using StudentManagement_System.Dto.Request;
using StudentManagement_System.Dto.Response;
using StudentManagement_System.Models;
using StudentManagement_System.Repository.Interface;
using StudentManagement_System.Service.Interface;

namespace StudentManagement_System.Service
{
    public class SemesterService : ISemesterService
    {
        public readonly IYearRepository _yearRepository;
        public readonly ISemesterRepository _semesterRepository;
        public readonly IMapper _mapper;
        public SemesterService(IYearRepository yearRepository, ISemesterRepository semesterRepository, IMapper mapper)
        {
            _yearRepository = yearRepository;
            _semesterRepository = semesterRepository;
            _mapper = mapper;
        }

        public async Task<List<SemesterResDto>> GetAllSemester()
        {
            var data = await _semesterRepository.GetAllSemester();
            return _mapper.Map<List<SemesterResDto>>(data);
        }

        public async Task<SemesterResDto> GetSemesterById(int id)
        {
            var data = await _semesterRepository.GetSemesterById(id);
            if(data == null)
            {
                throw new Exception("Semester not found!!!");
            }
            return _mapper.Map<SemesterResDto>(data);
        }

        public async Task<SemesterResDto> SaveChangeSemester(SemesterReqDto req)
        {
            if(req == null)
            {
                throw new Exception("Semester can't be empty");
            }
            if(await _yearRepository.GetYearById(req.YearId) == null)
            {
                throw new InvalidOperationException("Year not found!!!");
            }
            if (req.EndDate <= req.StartDate)
            {
                throw new InvalidOperationException("End date must be after start date.");
            }
            Semester semester;
            if(req.Id == 0)
            {
                semester = _mapper.Map<Semester>(req);
                semester = await _semesterRepository.CreateSemester(semester);
            }else
            {
                var data = await _semesterRepository.GetSemesterById(req.Id);
                if(data == null)
                {
                    throw new Exception("Semester not found!!");
                }
                _mapper.Map(req, data);
                await _semesterRepository.UpdateSemester(data);
                semester = data;
            }
            return _mapper.Map<SemesterResDto>(semester);
        }

        public async Task<SemesterResDto> DeleteSemester(int id)
        {
            var data = await _semesterRepository.GetSemesterById(id);
            if(data == null)
            {
                throw new Exception($"No semester id {id}");
            }
            await _semesterRepository.DeleteSemester(data);
            return _mapper.Map<SemesterResDto>(data);
        }
    }
}
