using StudentManagement_System.Dto.Request;
using StudentManagement_System.Dto.Response;

namespace StudentManagement_System.Service.Interface
{
    public interface ISubjectGroupService
    {
        Task<List<SubjectGroupResDto>> GetAllSubjectGroup();
        Task<SubjectGroupResDto> GetSubjectGroupById(int id);
        Task<SubjectGroupResDto> SaveChangeSubjectGroup(SubjectGroupReqDto req);
        Task<bool> DeleteSubjectGroup(int id);
    }
}
