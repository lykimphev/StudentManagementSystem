using StudentManagement_System.Dto.Request;
using StudentManagement_System.Dto.Response;

namespace StudentManagement_System.Service.Interface
{
    public interface IDegreeService
    {
        Task<List<DegreeResDto>> GetAllDegree();
        Task<DegreeResDto> GetDegreeById(int id);
        Task<DegreeResDto> SaveChangeDegree(DegreeReqDto degreeRequest);
        Task<DegreeResDto> DeleteDegree(int id);
    }
}
