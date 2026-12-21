using StudentManagement_System.Models;

namespace StudentManagement_System.Repository.Interface
{
    public interface ITeacherRepository
    {
        Task<List<Teacher>> GetAllTeacher();
        Task<Teacher?> GetTeacherById(int id);
        Task<Teacher> CreateTeacher(Teacher teacher);
        Task<Teacher> UpdateTeacher(Teacher teacher);
        Task<Teacher> DeleteTeacher(Teacher teacher);
    }
}
