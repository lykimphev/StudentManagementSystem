using StudentManagement_System.Dto.Request;
using StudentManagement_System.Dto.Response;

namespace StudentManagement_System.Service.Interface
{
    public interface IStudentService
    {
        Task<List<StudentResDto>> GetAllStudent();
        Task<StudentResDto> GetStudentById(int id);
        Task<StudentResDto> SaveChangeStudent(StudentReqDto studentRequest);
        Task<StudentResDto> DeleteStudent(int id);
    }
}
