using StudentManagement_System.Models;

namespace StudentManagement_System.Repository.Interface
{
    public interface IStudentRepository
    {
        Task<List<Student>> GetAllStudent();
        Task<Student?> GetStudentById(int id);
        Task<bool> IsCodeUsed(string code, int exceptId);
        Task<Student> CreateStudent(Student student);
        Task<Student> UpdateStudent(Student student);
        Task<Student> DeleteStudent(Student student);
    }
}
