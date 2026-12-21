using StudentManagement_System.Models;

namespace StudentManagement_System.Repository.Interface
{
    public interface IEnrollmentRepository
    {
        Task<List<Enrollment>> GetAllEnrollment();
        Task<Enrollment?> GetEnrollmentById(int id);
        Task<Enrollment> CreateEnrollment(Enrollment enrollment);
        Task<Enrollment> UpdateEnrollment(Enrollment enrollment);
        Task<Enrollment> DeleteEnrollment(Enrollment enrollment);
    }
}
