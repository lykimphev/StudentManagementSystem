using StudentManagement_System.Models;

namespace StudentManagement_System.Repository.Interface
{
    public interface IStudentGroupRepository
    {
        Task<List<StudentGroup>> GetAllStudentGroup();
        Task<StudentGroup?> GetStudentGroupById(int id);
        Task<StudentGroup> CreateStudentGroup(StudentGroup studentGroup);
        Task<StudentGroup> UpdateStudentGroup(StudentGroup studentGroup);
        Task<bool> DeleteStudentGroup(StudentGroup studentGroup);
    }
}
