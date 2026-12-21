using StudentManagement_System.Models;

namespace StudentManagement_System.Repository.Interface
{
    public interface IYearRepository
    {
        Task<List<Year>> GetAllYear();
        Task<Year?> GetYearById(int id);
        Task<Year> CreateYear(Year year);
        Task<Year> UpdateYear(Year year);
        Task<Year> DeleteYear(Year year);
    }
}
