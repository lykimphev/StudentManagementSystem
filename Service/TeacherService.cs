using StudentManagement_System.Service.Interface;
using StudentManagement_System.Repository.Interface;
using StudentManagement_System.Dto.Response;
using StudentManagement_System.Dto.Request;
using StudentManagement_System.Models;
using AutoMapper;

namespace StudentManagement_System.Service
{
    public class TeacherService : ITeacherService
    {
        private readonly ITeacherRepository _teacherRepository;
        private readonly IMapper _mapper;
        public TeacherService(ITeacherRepository teacherRepository, IMapper mapper)
        {
            _teacherRepository = teacherRepository;
            _mapper = mapper;
        }

        public async Task<List<TeacherResDto>> GetAllTeacher()
        {
            var data = await _teacherRepository.GetAllTeacher();
            return _mapper.Map<List<TeacherResDto>>(data);
        }

        public async Task<TeacherResDto?> GetTeacherById(int id)
        {
            var data = await _teacherRepository.GetTeacherById(id);
            if(data == null)
            {
                throw new Exception("Teacher not found!!!");
            }
            return _mapper.Map<TeacherResDto?>(data);
        }

        public async Task<TeacherResDto> SaveChangeTeacher(TeacherReqDto req)
        {
            if(req == null)
            {
                throw new Exception("Teacher can't be empty");
            }
            Teacher teacher;
            if(req.Id == 0)
            {
                teacher = _mapper.Map<Teacher>(req);
                teacher = await _teacherRepository.CreateTeacher(teacher);
            }
            else
            {
                var data = await _teacherRepository.GetTeacherById(req.Id);
                if(data  == null)
                {
                    throw new Exception("Teacher not found!!!");
                }
                _mapper.Map(req, data);
                await _teacherRepository.UpdateTeacher(data);
                teacher = data;
            }
            return _mapper.Map<TeacherResDto>(teacher);
        }

        public async Task<TeacherResDto> DeleteTeacher(int id)
        {
            var data = await _teacherRepository.GetTeacherById(id);
            if( data == null)
            {
                throw new Exception("Teacher not found!!");
            }
            await _teacherRepository.DeleteTeacher(data);
            return _mapper.Map<TeacherResDto>(data);
        }
    }
}
