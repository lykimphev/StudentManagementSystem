using StudentManagement_System.Dto.Request;
using StudentManagement_System.Dto.Response;

namespace StudentManagement_System.Service.Interface
{
    public interface IStudentGroupService
    {
        Task<List<StudentGroupResDto>> GetAllStudentGroup();
        Task<StudentGroupResDto> GetStudentGroupById(int id);
        Task<StudentGroupResDto> SaveChangeStudentGroup(StudentGroupReqDto req);
        Task<bool> DeleteStudentGroup(int id);
    }
}
