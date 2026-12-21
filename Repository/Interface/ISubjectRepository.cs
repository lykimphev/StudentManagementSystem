using StudentManagement_System.Models;

namespace StudentManagement_System.Repository.Interface
{
    public interface ISubjectRepository
    {
        Task<List<Subject>> GetAllSubject();
        Task<Subject?> GetSubjectById(int id);
        Task<Subject> CreateSubject(Subject subject);
        Task<Subject> UpdateSubject(Subject subject);
        Task<bool> DeleteSubject(Subject subject);
    }
}
