using StudentManagement_System.Dto.Request;
using StudentManagement_System.Dto.Response;

namespace StudentManagement_System.Service.Interface
{
    public interface IGradeService
    {
        Task<List<GradeResDto>> GetAllGrade();
        Task<GradeResDto> GetGradeById(int id);
        Task<GradeResDto> SaveChangeGrade(GradeReqDto gradeRequest);
        Task<GradeResDto> DeleteGrade(int id);
    }
}
