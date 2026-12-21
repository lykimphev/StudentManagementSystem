using StudentManagement_System.Dto.Request;
using StudentManagement_System.Dto.Response;


namespace StudentManagement_System.Service.Interface
{
    public interface IEnrollmentService
    {
        Task<List<EnrollmentResDto>> GetAllEnrollments();
        Task<EnrollmentResDto?> GetEnrollmentById(int id);
        Task<EnrollmentResDto> SaveChangeEnrollment(EnrollmentReqDto enrollmentReqDto);
        Task<EnrollmentResDto> DeleteEnrollment(int id);
    }
}
