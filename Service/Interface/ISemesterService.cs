using StudentManagement_System.Dto.Response;
using StudentManagement_System.Dto.Request;

namespace StudentManagement_System.Service.Interface
{
    public interface ISemesterService
    {
        Task<List<SemesterResDto>> GetAllSemester();
        Task<SemesterResDto> GetSemesterById(int id);
        Task<SemesterResDto> SaveChangeSemester(SemesterReqDto semesterReqDto);
        Task<SemesterResDto> DeleteSemester(int id);
    }
}
