using StudentManagement_System.Models;

namespace StudentManagement_System.Repository.Interface
{
    public interface ISubjectGroupRepository
    {
        Task<List<SubjectGroup>> GetAllSubjectGroup();
        Task<SubjectGroup?> GetSubjectGroupById(int id);
        Task<SubjectGroup> CreateSubjectGroup(SubjectGroup subjectGroup);
        Task<SubjectGroup> UpdateSubjectGroup(SubjectGroup subjectGroup);
        Task<bool> DeleteSubjectGroup(SubjectGroup subjectGroup);
    }
}
