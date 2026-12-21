using AutoMapper;
using StudentManagement_System.Dto.Request;
using StudentManagement_System.Dto.Response;
using StudentManagement_System.Models;
using StudentManagement_System.Repository.Interface;
using StudentManagement_System.Service.Interface;

namespace StudentManagement_System.Service
{
    public class SubjectGroupService : ISubjectGroupService
    {
        private readonly ISubjectGroupRepository _subjectGroupRepository;
        private readonly IMapper _mapper;

        public SubjectGroupService(ISubjectGroupRepository subjectGroupRepository, IMapper mapper)
        {
            _subjectGroupRepository = subjectGroupRepository;
            _mapper = mapper;
        }

        public async Task<List<SubjectGroupResDto>> GetAllSubjectGroup()
        {
            var data = await _subjectGroupRepository.GetAllSubjectGroup();
            return _mapper.Map<List<SubjectGroupResDto>>(data);
        }

        public async Task<SubjectGroupResDto> GetSubjectGroupById(int id)
        {
            var data = await _subjectGroupRepository.GetSubjectGroupById(id);
            if (data == null)
            {
                throw new Exception("SubjectGroup not found!");
            }
            return _mapper.Map<SubjectGroupResDto>(data);
        }

        public async Task<SubjectGroupResDto> SaveChangeSubjectGroup(SubjectGroupReqDto req)
        {
            if (req == null)
            {
                throw new ArgumentNullException(nameof(req), "SubjectGroup request cannot be null");
            }

            SubjectGroup subjectGroup;
            if (req.Id == 0)
            {
                subjectGroup = _mapper.Map<SubjectGroup>(req);
                subjectGroup = await _subjectGroupRepository.CreateSubjectGroup(subjectGroup);
            }
            else
            {
                var existing = await _subjectGroupRepository.GetSubjectGroupById(req.Id);
                if (existing == null)
                {
                    throw new InvalidOperationException($"SubjectGroup with ID {req.Id} not found!");
                }
                _mapper.Map(req, existing);
                subjectGroup = await _subjectGroupRepository.UpdateSubjectGroup(existing);
            }

            return _mapper.Map<SubjectGroupResDto>(subjectGroup);
        }

        public async Task<bool> DeleteSubjectGroup(int id)
        {
            var data = await _subjectGroupRepository.GetSubjectGroupById(id);
            if (data == null)
            {
                throw new Exception("SubjectGroup not found!");
            }
            return await _subjectGroupRepository.DeleteSubjectGroup(data);
        }
    }
}
