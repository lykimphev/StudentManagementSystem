using AutoMapper;
using StudentManagement_System.Dto.Request;
using StudentManagement_System.Dto.Response;
using StudentManagement_System.Models;
using StudentManagement_System.Repository.Interface;
using StudentManagement_System.Service.Interface;

namespace StudentManagement_System.Service
{
    public class GroupService : IGroupService
    {
        private readonly IGroupRepository _groupRepository;
        private readonly ISemesterRepository _semesterRepository;
        private readonly ITeacherRepository _teacherRepository;
        private readonly IStudyTimeRepository _studyTimeRepository;
        private readonly IRoomRepository _roomRepository;
        private readonly IMapper _mapper;

        public GroupService(
            IGroupRepository groupRepository,
            ISemesterRepository semesterRepository,
            ITeacherRepository teacherRepository,
            IStudyTimeRepository studyTimeRepository,
            IRoomRepository roomRepository,
            IMapper mapper)
        {
            _groupRepository = groupRepository;
            _semesterRepository = semesterRepository;
            _teacherRepository = teacherRepository;
            _studyTimeRepository = studyTimeRepository;
            _roomRepository = roomRepository;
            _mapper = mapper;
        }

        public async Task<List<GroupResDto>> GetAllGroup()
        {
            var data = await _groupRepository.GetAllGroup();
            return _mapper.Map<List<GroupResDto>>(data);
        }

        public async Task<GroupResDto> GetGroupById(int id)
        {
            var data = await _groupRepository.GetGroupById(id);
            if (data == null)
            {
                throw new Exception("Group not found!");
            }
            return _mapper.Map<GroupResDto>(data);
        }

        public async Task<GroupResDto> SaveChangeGroup(GroupReqDto req)
        {
            if (req == null)
            {
                throw new ArgumentNullException(nameof(req), "Group request cannot be null");
            }

            if (await _semesterRepository.GetSemesterById(req.SemesterId) == null)
                throw new InvalidOperationException($"Semester with ID {req.SemesterId} not found!");

            if (await _teacherRepository.GetTeacherById(req.TeacherId) == null)
                throw new InvalidOperationException($"Teacher with ID {req.TeacherId} not found!");

            if (await _studyTimeRepository.GetStudyTimeById(req.StudyTimeId) == null)
                throw new InvalidOperationException($"StudyTime with ID {req.StudyTimeId} not found!");

            if (await _roomRepository.GetRoomById(req.RoomId) == null)
                throw new InvalidOperationException($"Room with ID {req.RoomId} not found!");

            Group group;
            if (req.Id == 0)
            {
                group = _mapper.Map<Group>(req);
                group = await _groupRepository.CreateGroup(group);
            }
            else
            {
                var existing = await _groupRepository.GetGroupById(req.Id);
                if (existing == null)
                {
                    throw new InvalidOperationException($"Group with ID {req.Id} not found!");
                }
                _mapper.Map(req, existing);
                group = await _groupRepository.UpdateGroup(existing);
            }

            return _mapper.Map<GroupResDto>(group);
        }

        public async Task<bool> DeleteGroup(int id)
        {
            var data = await _groupRepository.GetGroupById(id);
            if (data == null)
            {
                throw new Exception("Group not found!");
            }
            data.Semester = null;
            data.Teacher = null;
            data.StudyTime = null;
            data.Room = null;
            return await _groupRepository.DeleteGroup(data);
        }
    }
}
