using StudentManagement_System.Models;

namespace StudentManagement_System.Repository.Interface
{
    public interface ISemesterRepository
    {
        Task<List<Semester>> GetAllSemester();
        Task<Semester?> GetSemesterById(int id);
        Task<Semester> CreateSemester(Semester semester);
        Task<Semester> UpdateSemester(Semester semester);
        Task<Semester> DeleteSemester(Semester semester);
    }
}
