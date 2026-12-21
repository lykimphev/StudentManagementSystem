using StudentManagement_System.Models;

namespace StudentManagement_System.Repository.Interface
{
    public interface IGroupRepository
    {
        Task<List<Group>> GetAllGroup();
        Task<Group?> GetGroupById(int id);
        Task<Group> CreateGroup(Group group);
        Task<Group> UpdateGroup(Group group);
        Task<bool> DeleteGroup(Group group);
    }
}
