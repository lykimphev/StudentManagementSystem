using StudentManagement_System.Dto.Request;
using StudentManagement_System.Dto.Response;

namespace StudentManagement_System.Service.Interface
{
    public interface IStudyTimeService
    {
        Task<List<StudyTimeResDto>> GetAllStudyTime();
        Task<StudyTimeResDto?> GetStudyTimeById(int id);
        Task<StudyTimeResDto> SaveChangeStudyTime(StudyTimeReqDto studytimeReq);
        Task<StudyTimeResDto> DeleteStudyTime(int id);
    }
}
