using StudentManagement_System.Dto.Response;
using StudentManagement_System.Dto.Request;

namespace StudentManagement_System.Service.Interface
{
    public interface IYearService
    {
        Task<List<YearResDto>> GetAllYear();
        Task<YearResDto> GetYearById(int id);
        Task<YearResDto> SaveChangeYear(YearReqDto yearReqDto);
        Task<YearResDto> DeleteYear(int id);
    }
}
