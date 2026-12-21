using AutoMapper;
using StudentManagement_System.Dto.Request;
using StudentManagement_System.Dto.Response;
using StudentManagement_System.Models;
using StudentManagement_System.Repository.Interface;
using StudentManagement_System.Service.Interface;

namespace StudentManagement_System.Service
{
    public class StudentGroupService : IStudentGroupService
    {
        private readonly IStudentGroupRepository _studentGroupRepository;
        private readonly IGroupRepository _groupRepository;
        private readonly IStudentRepository _studentRepository;
        private readonly IMapper _mapper;

        public StudentGroupService(
            IStudentGroupRepository studentGroupRepository,
            IGroupRepository groupRepository,
            IStudentRepository studentRepository,
            IMapper mapper)
        {
            _studentGroupRepository = studentGroupRepository;
            _groupRepository = groupRepository;
            _studentRepository = studentRepository;
            _mapper = mapper;
        }

        public async Task<List<StudentGroupResDto>> GetAllStudentGroup()
        {
            var data = await _studentGroupRepository.GetAllStudentGroup();
            return _mapper.Map<List<StudentGroupResDto>>(data);
        }

        public async Task<StudentGroupResDto> GetStudentGroupById(int id)
        {
            var data = await _studentGroupRepository.GetStudentGroupById(id);
            if (data == null)
            {
                throw new Exception("StudentGroup not found!");
            }
            return _mapper.Map<StudentGroupResDto>(data);
        }

        public async Task<StudentGroupResDto> SaveChangeStudentGroup(StudentGroupReqDto req)
        {
            if (req == null)
            {
                throw new ArgumentNullException(nameof(req), "StudentGroup request cannot be null");
            }

            if (await _groupRepository.GetGroupById(req.GroupId) == null)
                throw new InvalidOperationException($"Group with ID {req.GroupId} not found!");

            if (await _studentRepository.GetStudentById(req.StudentId) == null)
                throw new InvalidOperationException($"Student with ID {req.StudentId} not found!");

            StudentGroup studentGroup;
            if (req.Id == 0)
            {
                studentGroup = _mapper.Map<StudentGroup>(req);
                studentGroup = await _studentGroupRepository.CreateStudentGroup(studentGroup);
            }
            else
            {
                var existing = await _studentGroupRepository.GetStudentGroupById(req.Id);
                if (existing == null)
                {
                    throw new InvalidOperationException($"StudentGroup with ID {req.Id} not found!");
                }
                _mapper.Map(req, existing);
                studentGroup = await _studentGroupRepository.UpdateStudentGroup(existing);
            }

            return _mapper.Map<StudentGroupResDto>(studentGroup);
        }

        public async Task<bool> DeleteStudentGroup(int id)
        {
            var data = await _studentGroupRepository.GetStudentGroupById(id);
            if (data == null)
            {
                throw new Exception("StudentGroup not found!");
            }
            data.Group = null;
            data.Student = null;
            return await _studentGroupRepository.DeleteStudentGroup(data);
        }
    }
}
