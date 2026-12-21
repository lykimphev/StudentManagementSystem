using StudentManagement_System.Service.Interface;
using StudentManagement_System.Repository.Interface;
using StudentManagement_System.Dto.Response;
using StudentManagement_System.Dto.Request;
using StudentManagement_System.Models;
using AutoMapper;

namespace StudentManagement_System.Service
{
    public class StudyTimeService : IStudyTimeService
    {
        private readonly IMapper _mapper;
        private readonly IStudyTimeRepository _studyTimeRepository;
        public StudyTimeService(IMapper mapper, IStudyTimeRepository studyTimeRepository)
        {
            _mapper = mapper;
            _studyTimeRepository = studyTimeRepository;
        }
        
        public async Task<List<StudyTimeResDto>> GetAllStudyTime()
        {
            var data = await _studyTimeRepository.GetAllStudyTime();
            return _mapper.Map<List<StudyTimeResDto>>(data);
        }
        public async Task<StudyTimeResDto?> GetStudyTimeById(int id)
        {
            var data = await _studyTimeRepository.GetStudyTimeById(id);
            if(data == null)
            {
                throw new Exception("StudyTime not found!!!");
            }
            return _mapper.Map<StudyTimeResDto?>(data);
        }
        public async Task<StudyTimeResDto> SaveChangeStudyTime(StudyTimeReqDto studyTimeReq)
        {
            if (studyTimeReq == null)
            {
                throw new Exception("StudyTime can't be empty");
            }
            StudyTime studyTime;
            if (studyTimeReq.Id == 0)
            {
                studyTime = _mapper.Map<StudyTime>(studyTimeReq);
                studyTime = await _studyTimeRepository.CreateStudyTime(studyTime);
            }
            else
            {
                var data = await _studyTimeRepository.GetStudyTimeById(studyTimeReq.Id);
                if (data == null)
                {
                    throw new Exception("StudyTime not found!!!");
                }
                _mapper.Map(studyTimeReq, data);
                await _studyTimeRepository.UpdateStudyTime(data);
                studyTime = data;
            }
            return _mapper.Map<StudyTimeResDto>(studyTime);
        }

        public async Task<StudyTimeResDto> DeleteStudyTime(int id)
        {
            var data = await _studyTimeRepository.GetStudyTimeById(id);
            if(data == null)
            {
                throw new Exception("StudyTime not found!!!");
            }
            await _studyTimeRepository.DeleteStudyTime(data);
            return _mapper.Map<StudyTimeResDto>(data);
        }
    }
}
