using AutoMapper;
using StudentManagement_System.Dto.Request;
using StudentManagement_System.Dto.Response;
using StudentManagement_System.Models;
using StudentManagement_System.Repository.Interface;
using StudentManagement_System.Service.Interface;

namespace StudentManagement_System.Service
{
    public class SubjectService : ISubjectService
    {
        private readonly ISubjectRepository _subjectRepository;
        private readonly ISubjectGroupRepository _subjectGroupRepository;
        private readonly IMapper _mapper;

        public SubjectService(
            ISubjectRepository subjectRepository,
            ISubjectGroupRepository subjectGroupRepository,
            IMapper mapper)
        {
            _subjectRepository = subjectRepository;
            _subjectGroupRepository = subjectGroupRepository;
            _mapper = mapper;
        }

        public async Task<List<SubjectResDto>> GetAllSubject()
        {
            var data = await _subjectRepository.GetAllSubject();
            return _mapper.Map<List<SubjectResDto>>(data);
        }

        public async Task<SubjectResDto> GetSubjectById(int id)
        {
            var data = await _subjectRepository.GetSubjectById(id);
            if (data == null)
            {
                throw new Exception("Subject not found!");
            }
            return _mapper.Map<SubjectResDto>(data);
        }

        public async Task<SubjectResDto> SaveChangeSubject(SubjectReqDto req)
        {
            if (req == null)
            {
                throw new ArgumentNullException(nameof(req), "Subject request cannot be null");
            }

            if (await _subjectGroupRepository.GetSubjectGroupById(req.SubjectGroupId) == null)
                throw new InvalidOperationException($"SubjectGroup with ID {req.SubjectGroupId} not found!");

            Subject subject;
            if (req.Id == 0)
            {
                subject = _mapper.Map<Subject>(req);
                subject = await _subjectRepository.CreateSubject(subject);
            }
            else
            {
                var existing = await _subjectRepository.GetSubjectById(req.Id);
                if (existing == null)
                {
                    throw new InvalidOperationException($"Subject with ID {req.Id} not found!");
                }
                _mapper.Map(req, existing);
                subject = await _subjectRepository.UpdateSubject(existing);
            }

            return _mapper.Map<SubjectResDto>(subject);
        }

        public async Task<bool> DeleteSubject(int id)
        {
            var data = await _subjectRepository.GetSubjectById(id);
            if (data == null)
            {
                throw new Exception("Subject not found!");
            }
            data.SubjectGroup = null;
            return await _subjectRepository.DeleteSubject(data);
        }
    }
}
