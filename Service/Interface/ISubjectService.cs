using StudentManagement_System.Dto.Request;
using StudentManagement_System.Dto.Response;

namespace StudentManagement_System.Service.Interface
{
    public interface ISubjectService
    {
        Task<List<SubjectResDto>> GetAllSubject();
        Task<SubjectResDto> GetSubjectById(int id);
        Task<SubjectResDto> SaveChangeSubject(SubjectReqDto req);
        Task<bool> DeleteSubject(int id);
    }
}
