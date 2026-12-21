using StudentManagement_System.Models;

namespace StudentManagement_System.Repository.Interface
{
    public interface IStudyTimeRepository
    {
        Task<List<StudyTime>> GetAllStudyTime();
        Task<StudyTime?> GetStudyTimeById(int id);
        Task<StudyTime> CreateStudyTime(StudyTime studyTime);
        Task<StudyTime> UpdateStudyTime(StudyTime studyTime);
        Task<StudyTime> DeleteStudyTime(StudyTime studyTime);
    }
}
