using StudentManagement_System.Models;

namespace StudentManagement_System.Repository.Interface
{
    public interface IDegreeRepository
    {
        Task<List<Degree>> GetAllDegree();
        Task<Degree?> GetDegreeById(int id);
        Task<Degree> CreateDegree(Degree degree);
        Task<Degree> UpdateDegree(Degree degree);
        Task<Degree> DeleteDegree(Degree degree);
    }
}
