using StudentManagement_System.Dto.Response;
using StudentManagement_System.Dto.Request;

namespace StudentManagement_System.Service.Interface
{
    public interface ITeacherService
    {
        Task<List<TeacherResDto>> GetAllTeacher();
        Task<TeacherResDto?> GetTeacherById(int id);
        Task<TeacherResDto> SaveChangeTeacher(TeacherReqDto teacherreq);
        Task<TeacherResDto> DeleteTeacher(int id);
    }
}
