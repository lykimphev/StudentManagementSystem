using StudentManagement_System.Models;

namespace StudentManagement_System.Repository.Interface
{
    public interface IGradeRepository
    {
        Task<List<Grade>> GetAllGrade();
        Task<Grade?> GetGradeById(int id);
        Task<Grade> CreateGrade(Grade grade);
        Task<Grade> UpdateGrade(Grade grade);
        Task<Grade> DeleteGrade(Grade grade);
        Task<bool> HasGradeInDegree(int degreeId);
    }
}
